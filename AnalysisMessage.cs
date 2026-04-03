namespace TCP_Test
{
    public static class AnalysisMessage
    {
        public static string Analysis(string message)
        {
            string[] messages = message.Split(',');
            string ReceiveMessage = string.Empty;
            switch (messages[0])
            {
                case "123":
                    ReceiveMessage = $"123";
                    break;
            }
            return ReceiveMessage;
        }
    }
}
