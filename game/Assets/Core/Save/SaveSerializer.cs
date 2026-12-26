// Versioned save envelope: {"schemaVersion":N,"checksum":"<sha256 hex>",
// "payload":{...}}. Hand-rolled JSON (no package owns the save format;
// Core has no UnityEngine, so JsonUtility is unavailable here anyway).
//
//  - checksum covers the RAW payload text as stored, so unknown fields
//    written by a same-version build still verify, and any byte-level
//    edit/truncation is detected. It detects corruption and casual
//    edits; it is NOT anti-cheat (client-side, single-player honesty).
//  - newer schema than this build understands: refused, never
//    half-loaded. Older: migrated one version at a time through the
//    ordered steps below, kept forever; one fixture per shipped
//    version is re-run in SaveSelfTests after every schema change.
//  - unknown payload fields are ignored; missing fields take defaults
//    (that is what makes additive changes within a version safe).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Eclipsia.Core.Save
{
    public enum SaveParseStatus
    {
        Ok,
        Corrupt,        // unparseable, checksum mismatch, or failed validation
        NewerVersion,   // written by a newer build: refuse, touch nothing
    }

    public sealed class SaveParseResult
    {
        public SaveParseStatus Status;
        public SaveData Data;                 // non-null only when Status == Ok
        public int FileSchemaVersion = -1;    // -1 when unreadable
        public bool WasMigrated;
        public string Error = "";
    }

    public static class SaveSerializer
    {
        public static string Serialize(SaveData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            string payload = WritePayload(data);
            var sb = new StringBuilder(payload.Length + 128);
            sb.Append("{\"schemaVersion\":");
            sb.Append(data.SchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"checksum\":\"");
            sb.Append(ChecksumHex(payload));
            sb.Append("\",\"payload\":");
            sb.Append(payload);
            sb.Append('}');
            return sb.ToString();
        }

        public static SaveParseResult Deserialize(string text)
        {
            var result = new SaveParseResult { Status = SaveParseStatus.Corrupt };
            if (string.IsNullOrEmpty(text)) { result.Error = "empty file"; return result; }

            JsonValue root;
            try { root = JsonParser.Parse(text); }
            catch (FormatException e) { result.Error = "json: " + e.Message; return result; }

            if (root.Kind != JsonKind.Object) { result.Error = "root is not an object"; return result; }

            JsonValue versionNode = root.Get("schemaVersion");
            JsonValue checksumNode = root.Get("checksum");
            JsonValue payloadNode = root.Get("payload");
            if (versionNode == null || versionNode.Kind != JsonKind.Number) { result.Error = "missing schemaVersion"; return result; }
            if (checksumNode == null || checksumNode.Kind != JsonKind.String) { result.Error = "missing checksum"; return result; }
            if (payloadNode == null || payloadNode.Kind != JsonKind.Object) { result.Error = "missing payload"; return result; }

            int version = (int)versionNode.Number;
            result.FileSchemaVersion = version;
            if (version > SaveData.CurrentSchemaVersion)
            {
                result.Status = SaveParseStatus.NewerVersion;
                result.Error = "save schema " + version + " is newer than this build (" +
                               SaveData.CurrentSchemaVersion + ")";
                return result;
            }
            if (version < 0) { result.Error = "negative schemaVersion"; return result; }

            string rawPayload = text.Substring(payloadNode.RawStart, payloadNode.RawLength);
            if (!string.Equals(ChecksumHex(rawPayload), checksumNode.String, StringComparison.OrdinalIgnoreCase))
            {
                result.Error = "checksum mismatch";
                return result;
            }

            SaveData data = ReadPayload(payloadNode);
            data.SchemaVersion = version;

            // Ordered one-step migrations, kept forever.
            while (data.SchemaVersion < SaveData.CurrentSchemaVersion)
            {
                if (!MigrateOneStep(data))
                {
                    result.Error = "no migration from schema " + data.SchemaVersion;
                    return result;
                }
                result.WasMigrated = true;
            }

            var errors = new List<string>();
            data.Validate(errors);
            if (errors.Count > 0)
            {
                result.Error = "validation: " + string.Join("; ", errors.ToArray());
                return result;
            }

            result.Status = SaveParseStatus.Ok;
            result.Data = data;
            result.Error = "";
            return result;
        }

        /// <summary>Advances data by exactly one schema version. False = no step.</summary>
        private static bool MigrateOneStep(SaveData data)
        {
            switch (data.SchemaVersion)
            {
                case 0:
                    // v0 (pre-release fixture): no deaths / discovered
                    // sanctuaries / cleared encounters. Defaults already
                    // applied by ReadPayload; just stamp the new version.
                    data.SchemaVersion = 1;
                    return true;
                default:
                    return false;
            }
        }

        public static string ChecksumHex(string payload)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(payload));
                var sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                return sb.ToString();
            }
        }

        // ---- canonical payload writer (fixed field order, sorted id lists
        // are the caller's job; we write lists as given) ----

        private static string WritePayload(SaveData d)
        {
            var sb = new StringBuilder(512);
            sb.Append('{');
            Num(sb, "chapter", d.Chapter); sb.Append(',');
            Num(sb, "playerLevel", d.PlayerLevel); sb.Append(',');
            Num(sb, "experience", d.Experience); sb.Append(',');
            Num(sb, "crystalShards", d.CrystalShards); sb.Append(',');
            Str(sb, "currentStepId", d.CurrentStepId ?? ""); sb.Append(',');
            Str(sb, "difficultyPresetId", d.DifficultyPresetId ?? ""); sb.Append(',');
            Dbl(sb, "difficultyDamageTaken", d.DifficultyDamageTaken); sb.Append(',');
            Dbl(sb, "difficultyDamageDealt", d.DifficultyDamageDealt); sb.Append(',');
            Dbl(sb, "difficultyEnemyHp", d.DifficultyEnemyHp); sb.Append(',');
            Dbl(sb, "difficultyWindup", d.DifficultyWindup); sb.Append(',');
            Dbl(sb, "difficultyEnemyRecovery", d.DifficultyEnemyRecovery); sb.Append(',');
            Dbl(sb, "difficultySoftAim", d.DifficultySoftAim); sb.Append(',');
            Num(sb, "difficultyAttackTokenDelta", d.DifficultyAttackTokenDelta); sb.Append(',');
            Str(sb, "lastSanctuaryId", d.LastSanctuaryId ?? ""); sb.Append(',');
            Ids(sb, "discoveredSanctuaryIds", d.DiscoveredSanctuaryIds); sb.Append(',');
            Num(sb, "deaths", d.Deaths); sb.Append(',');
            Str(sb, "currentRegionId", d.CurrentRegionId ?? ""); sb.Append(',');
            Dbl(sb, "positionX", d.PositionX); sb.Append(',');
            Dbl(sb, "positionY", d.PositionY); sb.Append(',');
            Ids(sb, "storyFlags", d.StoryFlags); sb.Append(',');
            Ids(sb, "collectedIds", d.CollectedIds); sb.Append(',');
            Ids(sb, "clearedEncounterIds", d.ClearedEncounterIds); sb.Append(',');
            Ids(sb, "unlockedSkillIds", d.UnlockedSkillIds); sb.Append(',');
            Num(sb, "playtimeSeconds", d.PlaytimeSeconds); sb.Append(',');
            Num(sb, "savedUtcTicks", d.SavedUtcTicks);
            sb.Append('}');
            return sb.ToString();
        }

        private static void Num(StringBuilder sb, string name, long value)
        {
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void Dbl(StringBuilder sb, string name, double value)
        {
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value.ToString("R", CultureInfo.InvariantCulture));
        }

        private static void Str(StringBuilder sb, string name, string value)
        {
            sb.Append('"').Append(name).Append("\":");
            WriteJsonString(sb, value);
        }

        private static void Ids(StringBuilder sb, string name, List<string> ids)
        {
            sb.Append('"').Append(name).Append("\":[");
            if (ids != null)
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    WriteJsonString(sb, ids[i] ?? "");
                }
            }
            sb.Append(']');
        }

        private static void WriteJsonString(StringBuilder sb, string value)
        {
            sb.Append('"');
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        // ---- payload reader: missing/wrong-typed fields take defaults,
        // then Validate() is the gate that refuses impossible values ----

        private static SaveData ReadPayload(JsonValue p)
        {
            var d = new SaveData();
            d.Chapter = (int)GetNumber(p, "chapter", d.Chapter);
            d.PlayerLevel = (int)GetNumber(p, "playerLevel", d.PlayerLevel);
            d.Experience = GetLong(p, "experience", d.Experience);
            d.CrystalShards = GetLong(p, "crystalShards", d.CrystalShards);
            // Additive fields (integrator): missing in older saves = the
            // defaults already on d ("" step, Standard sliders).
            d.CurrentStepId = GetString(p, "currentStepId", "");
            d.DifficultyPresetId = GetString(p, "difficultyPresetId", "");
            d.DifficultyDamageTaken = GetNumber(p, "difficultyDamageTaken", 1.0);
            d.DifficultyDamageDealt = GetNumber(p, "difficultyDamageDealt", 1.0);
            d.DifficultyEnemyHp = GetNumber(p, "difficultyEnemyHp", 1.0);
            d.DifficultyWindup = GetNumber(p, "difficultyWindup", 1.0);
            d.DifficultyEnemyRecovery = GetNumber(p, "difficultyEnemyRecovery", 1.0);
            d.DifficultySoftAim = GetNumber(p, "difficultySoftAim", 1.0);
            d.DifficultyAttackTokenDelta =
                (int)GetNumber(p, "difficultyAttackTokenDelta", 0);
            d.LastSanctuaryId = GetString(p, "lastSanctuaryId", "");
            d.DiscoveredSanctuaryIds = GetIds(p, "discoveredSanctuaryIds");
            d.Deaths = (int)GetNumber(p, "deaths", 0);
            d.CurrentRegionId = GetString(p, "currentRegionId", "");
            d.PositionX = GetNumber(p, "positionX", 0.0);
            d.PositionY = GetNumber(p, "positionY", 0.0);
            d.StoryFlags = GetIds(p, "storyFlags");
            d.CollectedIds = GetIds(p, "collectedIds");
            d.ClearedEncounterIds = GetIds(p, "clearedEncounterIds");
            d.UnlockedSkillIds = GetIds(p, "unlockedSkillIds");
            d.PlaytimeSeconds = GetLong(p, "playtimeSeconds", 0);
            d.SavedUtcTicks = GetLong(p, "savedUtcTicks", 0);
            return d;
        }

        private static double GetNumber(JsonValue obj, string name, double fallback)
        {
            JsonValue v = obj.Get(name);
            return v != null && v.Kind == JsonKind.Number ? v.Number : fallback;
        }

        private static long GetLong(JsonValue obj, string name, long fallback)
        {
            JsonValue v = obj.Get(name);
            if (v == null || v.Kind != JsonKind.Number) return fallback;
            long n;
            return long.TryParse(v.RawText, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)
                ? n : (long)v.Number;
        }

        private static string GetString(JsonValue obj, string name, string fallback)
        {
            JsonValue v = obj.Get(name);
            return v != null && v.Kind == JsonKind.String ? v.String : fallback;
        }

        private static List<string> GetIds(JsonValue obj, string name)
        {
            var ids = new List<string>();
            JsonValue v = obj.Get(name);
            if (v == null || v.Kind != JsonKind.Array) return ids;
            for (int i = 0; i < v.Items.Count; i++)
                if (v.Items[i].Kind == JsonKind.String) ids.Add(v.Items[i].String);
            return ids;
        }
    }

    // ---- minimal JSON parser: enough for the envelope, records the raw
    // span of each value so the checksum can cover payload bytes verbatim.

    internal enum JsonKind { Object, Array, String, Number, Bool, Null }

    internal sealed class JsonValue
    {
        public JsonKind Kind;
        public string String;
        public double Number;
        public string RawText; // numbers only: exact integer parse (ticks exceed double precision)
        public List<JsonValue> Items;
        public Dictionary<string, JsonValue> Members;
        public int RawStart;
        public int RawLength;

        public JsonValue Get(string name)
        {
            JsonValue v;
            return Members != null && Members.TryGetValue(name, out v) ? v : null;
        }
    }

    internal sealed class JsonParser
    {
        private readonly string _s;
        private int _i;
        private const int MaxDepth = 32;

        private JsonParser(string s) { _s = s; }

        public static JsonValue Parse(string s)
        {
            var p = new JsonParser(s);
            p.SkipWs();
            JsonValue v = p.ParseValue(0);
            p.SkipWs();
            if (p._i != s.Length) throw new FormatException("trailing data at " + p._i);
            return v;
        }

        private void SkipWs()
        {
            while (_i < _s.Length && (_s[_i] == ' ' || _s[_i] == '\t' || _s[_i] == '\n' || _s[_i] == '\r')) _i++;
        }

        private char Peek()
        {
            if (_i >= _s.Length) throw new FormatException("unexpected end of input");
            return _s[_i];
        }

        private JsonValue ParseValue(int depth)
        {
            if (depth > MaxDepth) throw new FormatException("nesting too deep");
            SkipWs();
            int start = _i;
            char c = Peek();
            JsonValue v;
            if (c == '{') v = ParseObject(depth);
            else if (c == '[') v = ParseArray(depth);
            else if (c == '"') v = new JsonValue { Kind = JsonKind.String, String = ParseString() };
            else if (c == 't') { Expect("true"); v = new JsonValue { Kind = JsonKind.Bool, Number = 1 }; }
            else if (c == 'f') { Expect("false"); v = new JsonValue { Kind = JsonKind.Bool, Number = 0 }; }
            else if (c == 'n') { Expect("null"); v = new JsonValue { Kind = JsonKind.Null }; }
            else v = ParseNumber();
            v.RawStart = start;
            v.RawLength = _i - start;
            return v;
        }

        private void Expect(string literal)
        {
            if (_i + literal.Length > _s.Length ||
                string.CompareOrdinal(_s, _i, literal, 0, literal.Length) != 0)
                throw new FormatException("expected " + literal + " at " + _i);
            _i += literal.Length;
        }

        private JsonValue ParseObject(int depth)
        {
            var v = new JsonValue { Kind = JsonKind.Object, Members = new Dictionary<string, JsonValue>() };
            _i++; // {
            SkipWs();
            if (Peek() == '}') { _i++; return v; }
            while (true)
            {
                SkipWs();
                if (Peek() != '"') throw new FormatException("expected object key at " + _i);
                string key = ParseString();
                SkipWs();
                if (Peek() != ':') throw new FormatException("expected ':' at " + _i);
                _i++;
                v.Members[key] = ParseValue(depth + 1);
                SkipWs();
                char c = Peek();
                if (c == ',') { _i++; continue; }
                if (c == '}') { _i++; return v; }
                throw new FormatException("expected ',' or '}' at " + _i);
            }
        }

        private JsonValue ParseArray(int depth)
        {
            var v = new JsonValue { Kind = JsonKind.Array, Items = new List<JsonValue>() };
            _i++; // [
            SkipWs();
            if (Peek() == ']') { _i++; return v; }
            while (true)
            {
                v.Items.Add(ParseValue(depth + 1));
                SkipWs();
                char c = Peek();
                if (c == ',') { _i++; continue; }
                if (c == ']') { _i++; return v; }
                throw new FormatException("expected ',' or ']' at " + _i);
            }
        }

        private string ParseString()
        {
            _i++; // opening quote
            var sb = new StringBuilder();
            while (true)
            {
                if (_i >= _s.Length) throw new FormatException("unterminated string");
                char c = _s[_i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (_i >= _s.Length) throw new FormatException("unterminated escape");
                char e = _s[_i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (_i + 4 > _s.Length) throw new FormatException("bad \\u escape");
                        int code;
                        if (!int.TryParse(_s.Substring(_i, 4), NumberStyles.HexNumber,
                                CultureInfo.InvariantCulture, out code))
                            throw new FormatException("bad \\u escape");
                        _i += 4;
                        sb.Append((char)code);
                        break;
                    default: throw new FormatException("bad escape \\" + e);
                }
            }
        }

        private JsonValue ParseNumber()
        {
            int start = _i;
            if (_i < _s.Length && _s[_i] == '-') _i++;
            while (_i < _s.Length && "0123456789.eE+-".IndexOf(_s[_i]) >= 0) _i++;
            if (_i == start) throw new FormatException("expected value at " + start);
            double n;
            if (!double.TryParse(_s.Substring(start, _i - start), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out n))
                throw new FormatException("bad number at " + start);
            return new JsonValue { Kind = JsonKind.Number, Number = n, RawText = _s.Substring(start, _i - start) };
        }
    }
}
