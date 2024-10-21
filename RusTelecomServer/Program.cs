using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Threading;


namespace RusTelecomServer {
    class Program {
        internal const string ADDRESS_URL = "http://127.0.0.1:8080/rustelecom/";

        internal static readonly JsonSerializerOptions JSON_SERIALIZER_OPTIONS_DEFAULT = new(JsonSerializerDefaults.Web) {
            IncludeFields = true
        };

        internal static RNGCryptoServiceProvider randomGenerator = new();
        internal static DataStorageProvider dataStorageProvider;

        private const string DATABASE_PATH = "RusTelecom_storage.sqlite";

        private static Timer dbCleaner;

        static void Main() {
            if (!HttpListener.IsSupported) {
                Console.WriteLine("[ERROR] HttpListener is not supported!");
                return;
            }

            dataStorageProvider = new(DATABASE_PATH);

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add(ADDRESS_URL);
            listener.Start();

            dbCleaner = new(DbCleaner_Elapsed, null, 0, 600000);
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " [INFO] Server started");
            Console.WriteLine("[INFO] URL: " + ADDRESS_URL);
#endif
            while (true) {
                HttpListenerContext context = listener.GetContext();
                Task.Factory.StartNew(ClientService.Serve, context);
            }
        }

        private static byte counter = 6;
        private static void DbCleaner_Elapsed(object state) {
            if (counter == 6) {
                counter = 0;
                dataStorageProvider.CleanUp();
            } else
                ++counter;

            dataStorageProvider.Dispose();
            dataStorageProvider = new(DATABASE_PATH);
        }
    }
}
