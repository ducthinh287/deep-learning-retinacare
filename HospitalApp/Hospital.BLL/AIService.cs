using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hospital.DTO;

namespace Hospital.BLL
{
    public class AIService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private readonly string _apiUrl;

        public AIService(string apiUrl = "http://127.0.0.1:8000/predict")
        {
            _apiUrl = apiUrl;
        }

        public async Task<DiagnosisResultDTO> PredictAsync(string imagePath)
        {
            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Khong tim thay file anh!", imagePath);

            using (var form = new MultipartFormDataContent())
            using (var fileStream = File.OpenRead(imagePath))
            {
                var content = new StreamContent(fileStream);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                form.Add(content, "file", Path.GetFileName(imagePath));

                var response = await _client.PostAsync(_apiUrl, form);
                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    throw new Exception(string.Format("AI Server bao loi ({0}): {1}", response.StatusCode, error));
                }

                string json = await response.Content.ReadAsStringAsync();

                int classId = 0;
                string diagnosis = "Unknown";
                double confidence = 0.0;

                var mClass = Regex.Match(json, "\"class_id\":\\s*(\\d+)");
                if (mClass.Success) int.TryParse(mClass.Groups[1].Value, out classId);

                var mDiag = Regex.Match(json, "\"diagnosis\":\\s*\"([^\"]+)\"");
                if (mDiag.Success) diagnosis = mDiag.Groups[1].Value;

                var mConf = Regex.Match(json, "\"confidence\":\\s*([\\d\\.]+)");
                if (mConf.Success) double.TryParse(mConf.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out confidence);

                return new DiagnosisResultDTO
                {
                    ClassId = classId,
                    Diagnosis = diagnosis,
                    Confidence = confidence
                };
            }
        }
    }
}
