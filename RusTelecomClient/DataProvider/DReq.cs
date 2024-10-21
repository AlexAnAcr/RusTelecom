using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Windows.Forms;

namespace RusTelecomClient {
    static class DReq {

        private static readonly MediaTypeWithQualityHeaderValue CONTENT_TYPE = new MediaTypeWithQualityHeaderValue("application/json");

        private static readonly JsonSerializerOptions JSON_SERIZLIZER_OPTIONS = new(JsonSerializerDefaults.Web) {
            IncludeFields = true
        };

        private static HttpClient client = new() { Timeout = TimeSpan.FromSeconds(60) };

        internal class Void { };

        internal static string SERVER_URL;

        internal static R MakeSafeRequest<R>(string fname, string token = null) {
            try {
                return MakeRequest<R>(fname, token);
            } catch {
                MessageBox.Show("Ошибка подключения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return default;
            }
        }

        internal static R MakeRequest<R>(string fname, string token = null) {
            if (fname == null || fname == "") throw new ArgumentNullException(nameof(fname));

            WebStructs.Intent bcontent = new() {
                intent = fname,
                token = token
            };

            byte[] json = JsonSerializer.SerializeToUtf8Bytes(bcontent, JSON_SERIZLIZER_OPTIONS);

            HttpContent hcontent = new ByteArrayContent(json);
            hcontent.Headers.ContentType = CONTENT_TYPE;

            Task<HttpResponseMessage> tresponse = client.PostAsync(SERVER_URL, hcontent);
            tresponse.Wait();

            HttpResponseMessage response = tresponse.Result;

            if (!response.IsSuccessStatusCode) {
                throw new Exception(response.StatusCode.ToString());
            }

            string rawcontent;
            using (var reader = new StreamReader(response.Content.ReadAsStream(), Encoding.UTF8)) {
                rawcontent = reader.ReadToEnd();
            }

            if (typeof(R) != typeof(Void)) {
                return JsonSerializer.Deserialize<R>(rawcontent, JSON_SERIZLIZER_OPTIONS);
            }
            return default;
        }

        internal static R MakeSafeRequest<R, T>(string fname, T payload, string token = null) {
            try {
                return MakeRequest<R, T>(fname, payload, token);
            } catch {
                MessageBox.Show("Ошибка подключения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return default;
            }
        }

        internal static R MakeRequest<R, T>(string fname, T payload, string token = null) {
            if (fname == null || fname == "") throw new ArgumentNullException(nameof(fname));

            WebStructs.Intent bcontent = new() {
                intent = fname,
                token = token,
                obj = payload
            };

            byte[] json = JsonSerializer.SerializeToUtf8Bytes(bcontent, JSON_SERIZLIZER_OPTIONS);

            HttpContent hcontent = new ByteArrayContent(json);
            hcontent.Headers.ContentType = CONTENT_TYPE;

            Task<HttpResponseMessage> tresponse = client.PostAsync(SERVER_URL, hcontent);
            tresponse.Wait();

            HttpResponseMessage response = tresponse.Result;

            if (!response.IsSuccessStatusCode) {
                throw new Exception(response.StatusCode.ToString());
            }

            string rawcontent;
            using (var reader = new StreamReader(response.Content.ReadAsStream(), Encoding.UTF8)) {
                rawcontent = reader.ReadToEnd();
            }

            if (typeof(R) != typeof(Void)) {
                return JsonSerializer.Deserialize<R>(rawcontent, JSON_SERIZLIZER_OPTIONS);
            }
            return default;
        }

        internal static T JustDeserialize<T>(object obj) {
            return JsonSerializer.Deserialize<T>(((JsonElement)obj).GetRawText(), JSON_SERIZLIZER_OPTIONS);
        }
    }
}
