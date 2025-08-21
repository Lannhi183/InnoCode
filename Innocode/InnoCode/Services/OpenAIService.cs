using InnoCode.Controllers;
using InnoCode.Helpers;

namespace InnoCode.Services
{
    public class OpenAIService
    {
        private readonly string _apiKey;
        private readonly SchoolInfoController _schoolController;
        private readonly NewController _newController;
        private readonly ChatHelper _chatHelper;

        public OpenAIService(string apiKey, NewController newController, SchoolInfoController schoolController)
        {
            _apiKey = apiKey;
            _newController = newController;
            _schoolController = schoolController;
            _chatHelper = new ChatHelper(apiKey);
        }

        private async Task<string> TranslateToVietnamese(string text)
        {
            var prompt = $"Translate the following paragraph into Vietnamese and shorten it to less than 150 meaningful words. If you break the printed word correctly, it is not necessary to write that word anymore.: {text}";
            return await _chatHelper.GetChatResponseAsync(prompt);
        }

        public async Task<string> GetChatResponseAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("API key is not provided.");
            }

            var schoolResponse = await _schoolController.GetAll();
            if (schoolResponse != null)
            {
                var schoolInfo = schoolResponse.FirstOrDefault(s => s.SchoolName.Contains(prompt, StringComparison.OrdinalIgnoreCase));
                if (schoolInfo != null)
                {
                    var translatedDescription = await TranslateToVietnamese(schoolInfo.SchoolDescription);
                    return $"Thông tin về trường: {schoolInfo.SchoolName} - {translatedDescription}";
                }
            }

            var newsResponse = await _newController.GetAll();
            if (newsResponse != null)
            {
                var news = newsResponse.FirstOrDefault(n => n.Title.Contains(prompt, StringComparison.OrdinalIgnoreCase));
                if (news != null)
                {
                    return $"Tin tức: {news.Title} - {news.ShortDescription}";
                }
            }

            var chatResponse = await _chatHelper.GetChatResponseAsync(prompt);

            if (chatResponse.Contains("FPT", StringComparison.OrdinalIgnoreCase))
            {
                return chatResponse;
            }
            else
            {
                return "Câu hỏi của bạn không liên quan đến FPT Education.";
            }
        }
    }
}