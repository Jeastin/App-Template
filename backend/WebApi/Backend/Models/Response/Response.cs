namespace Backend.Models.Response
{
    public class Response
    {
        protected readonly List<Message> _messages = new();

        public bool OperationSuccess { get; set; } = true;

        public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

        public bool IsError =>
            !OperationSuccess ||
            _messages.Any(m =>
                m.MsgType == MessageType.BusinessError ||
                m.MsgType == MessageType.SystemError ||
                m.MsgType == MessageType.Validation);

        public void AddMessage(Message message)
        {
            if (message == null) return;

            _messages.Add(message);

            if (IsErrorType(message.MsgType))
            {
                OperationSuccess = false;
            }
        }

        public void AddMessage(string msgCode, MessageType msgType = MessageType.Informational)
        {
            AddMessage(new Message
            {
                MsgCode = msgCode,
                MsgType = msgType
            });
        }

        public void Merge(Response response)
        {
            if (response == null) return;

            _messages.AddRange(response._messages);

            if (!response.OperationSuccess)
            {
                OperationSuccess = false;
            }
        }

        protected bool IsErrorType(MessageType type)
        {
            return type == MessageType.BusinessError ||
                   type == MessageType.SystemError ||
                   type == MessageType.Validation;
        }
    }

    public class Response<T> : Response {
        public T? Data { get; set; }
    }
}