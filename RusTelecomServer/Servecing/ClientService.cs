using System;
using System.Net;
using System.Text;
using System.Text.Json;
using System.IO;


namespace RusTelecomServer {
    static partial class ClientService {

        public static void Serve(object contextObj) {
            HttpListenerRequest request = ((HttpListenerContext)contextObj).Request;
            HttpListenerResponse response = ((HttpListenerContext)contextObj).Response;

            if (request.HttpMethod != "POST") {
#if DEBUG
                Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " [ERROR] New UNKNOWN request");
#endif
                response.StatusCode = 405;
                response.Close();
            }
#if DEBUG
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " [INFO] New POST request");
#endif
            var headers = request.QueryString;
            if (headers.Count != 0) {
                response.StatusCode = 400;
                response.Close();
                return;
            }

            if (request.ContentType == null || !request.ContentType.ToLower().Contains("application/json")) {
                response.StatusCode = 415;
                response.Close();
                return;
            }

            WebStructs.Intent intent = null;
            {
                string objectString;
                using (var reader = new StreamReader(request.InputStream, Encoding.UTF8))
                    objectString = reader.ReadToEnd();

                try {
                    intent = JsonSerializer.Deserialize<WebStructs.Intent>(objectString, Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                } catch {
                    response.StatusCode = 409;
                    response.Close();
                    return;
                }
            }

            object responseObj = null;

            switch (intent.intent) {
                case "Login": {
                    WebStructs.LoginData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.LoginData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }

                    if (IsNull(data.password_sha1_base64)) { //Validation
                        CloseResponse(response, 422);
                        return;
                    }

                    try {
                        responseObj = Program.dataStorageProvider.Login(data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Any
                case "UnLogin": {
                    try {
                        Program.dataStorageProvider.UnLogin(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Any
                case "GetAvailRoles": {
                    try {
                        responseObj = Program.dataStorageProvider.GetAvailRoles(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Any
                case "GetSomeNumbers": {
                    try {
                        responseObj = Program.dataStorageProvider.GetSomeNumbers(intent.token, ((JsonElement)intent.obj).GetUInt16());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Any
                case "ViewTimeSlots": {
                    responseObj = Program.dataStorageProvider.ViewTimeSlots();
                    break;
                } //Any
                case "ViewStations": {
                    responseObj = Program.dataStorageProvider.ViewStations();
                    break;
                } //Any
                case "ViewTariffsDetails": {
                    responseObj = Program.dataStorageProvider.ViewTariffsDetails();
                    break;
                } //Any
                case "ViewTariffDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewTariffDetails(((JsonElement)intent.obj).GetUInt16());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Any

                case "Register": {
                    WebStructs.RegisterClientData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.RegisterClientData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }

                    if (data.passport.ToString().Length > 10 ||
                        IsNull(data.password_sha1_base64) || data.password_sha1_base64.Length != 28 ||
                        IsNoE(data.name) || data.name.Length > 40) { //Validation
                        CloseResponse(response, 422);
                        return;
                    }

                    try {
                        Program.dataStorageProvider.Register(data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Client
                case "ViewSelfProfile": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfProfile(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "ViewSelfPays": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfPays(intent.token, ((JsonElement)intent.obj).GetUInt64());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "ViewSelfTicketDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfTicketDetails(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "ViewSelfTicketsDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfTicketsDetails(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "ViewSelfPhoneDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfPhoneDetails(intent.token, ((JsonElement)intent.obj).GetUInt64());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "ViewSelfPhonesDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewSelfPhonesDetails(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Client
                case "CreateTicket_AddPhone": {
                    WebStructs.CreateTicket_PhoneAddData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.CreateTicket_PhoneAddData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }

                    if (data.number.ToString().Length > 10 ||
                        IsNoE(data.setup_address)) { //Validation
                        CloseResponse(response, 422);
                        return;
                    }

                    try {
                        Program.dataStorageProvider.CreateTicket_AddPhone(intent.token, data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Client
                case "CreateTicket_RemovePhone": {
                    WebStructs.CreateTicket_PhoneRemoveData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.CreateTicket_PhoneRemoveData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);

                        Program.dataStorageProvider.CreateTicket_RemovePhone(intent.token, data);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Client
                case "CreateTicket_ChangeTariff": {
                    WebStructs.CreateTicket_ChangeTariffData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.CreateTicket_ChangeTariffData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);

                        Program.dataStorageProvider.CreateTicket_ChangeTariff(intent.token, data);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Client
                case "CreateTicket_Pay": {
                    WebStructs.CreateTicket_PayData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.CreateTicket_PayData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);

                        Program.dataStorageProvider.CreateTicket_Pay(intent.token, data);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Client

                case "ListUnhandedStaffsTickets": {
                    try {
                        responseObj = Program.dataStorageProvider.ListUnhandedStaffsTickets(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Staff
                case "ListTakenTickets": {
                    try {
                        responseObj = Program.dataStorageProvider.ListTakenTickets(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Staff
                case "ViewClientProfile": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewClientProfile(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Staff
                case "TakeTicket": {
                    try {
                        Program.dataStorageProvider.TakeTicket(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Staff
                case "ViewPhonePays": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewPhonePays(intent.token, ((JsonElement)intent.obj).GetUInt64());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Staff
                case "ListDebtPhoneNumbers": {
                    try {
                        responseObj = Program.dataStorageProvider.ListDebtPhoneNumbers(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Staff
                case "DoneTakenTicket": {
                    try {
                        Program.dataStorageProvider.DoneTakenTicket(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Staff
                case "CancelTakenTicket": {
                    try {
                        Program.dataStorageProvider.CancelTakenTicket(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Staff
                case "CloseDebtPhoneNumber": {
                    try {
                        Program.dataStorageProvider.CloseDebtPhoneNumber(intent.token, ((JsonElement)intent.obj).GetUInt64());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Staff
                case "AccountPayedPhoneNumber": {
                    try {
                        Program.dataStorageProvider.AccountPayedPhoneNumber(intent.token, ((JsonElement)intent.obj).GetUInt64());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Staff

                case "AddStaff": {
                    WebStructs.RegisterStaffData data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.RegisterStaffData>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }

                    if (data.passport.ToString().Length > 10 ||
                        IsNull(data.password_sha1_base64) || data.password_sha1_base64.Length != 28 ||
                        IsNoE(data.name) || data.name.Length > 40) { //Validation
                        CloseResponse(response, 422);
                        return;
                    }

                    try {
                        Program.dataStorageProvider.AddStaff(intent.token, data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "AddStation": {
                    WebStructs.Station data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.Station>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    
                        Program.dataStorageProvider.AddStation(intent.token, data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "AddTariff": {
                    WebStructs.CreateTariff data;
                    try {
                        data = JsonSerializer.Deserialize<WebStructs.CreateTariff>(((JsonElement)intent.obj).GetRawText(), Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
                    } catch {
                        CloseResponse(response, 422);
                        return;
                    }

                    if (data.amount == 0 ||
                        IsNoE(data.name) || data.name.Length > 40 ||
                        IsNoE(data.description) || data.description.Length > 250) { //Validation
                        CloseResponse(response, 422);
                        return;
                    }

                    try {
                        Program.dataStorageProvider.AddTariff(intent.token, data);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "ViewStaff": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewStaff(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Director
                case "ViewStaffTicketDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewStaffTicketDetails(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Director
                case "RemoveStaff": {
                    try {
                        Program.dataStorageProvider.RemoveStaff(intent.token, ((JsonElement)intent.obj).GetUInt32());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "RemoveStation": {
                    try {
                        Program.dataStorageProvider.RemoveStation(intent.token, ((JsonElement)intent.obj).GetUInt16());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "RemoveTariff": {
                    try {
                        Program.dataStorageProvider.RemoveTariff(intent.token, ((JsonElement)intent.obj).GetUInt16());
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    CloseResponse(response, 200);
                    return;
                } //Director
                case "ViewTariffsExtraDetails": {
                    try {
                        responseObj = Program.dataStorageProvider.ViewTariffsExtraDetails(intent.token);
                    } catch {
                        CloseResponse(response, 400);
                        return;
                    }
                    break;
                } //Director

                default:
                    response.StatusCode = 400;
                    response.Close();
                    return;
            }

            response.ContentEncoding = Encoding.UTF8;
            response.ContentType = "application/json; charset=utf-8";

            byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(responseObj, Program.JSON_SERIALIZER_OPTIONS_DEFAULT);
            response.ContentLength64 = buffer.Length;

            Stream responseStream = response.OutputStream;
            responseStream.Write(buffer, 0, buffer.Length);
            responseStream.Close();

            CloseResponse(response, 200);
        }

        static void CloseResponse(HttpListenerResponse response, int code) {
            response.StatusCode = code;
            response.Close();
        }

        static bool IsNull(string str) {
            return str == null;
        }

        static bool IsNoE(string str) {
            return str == null || str.Trim() == "";
        }
    }
}
