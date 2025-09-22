namespace browser.stack
{
    public class StackBrowser
    {
        private Stack<string?> _forwardStack;
        private Stack<string?> _backwardStack;
        private string? _current;
        
        public StackBrowser()
        {
            this._forwardStack = [];
            this._backwardStack = [];
            this._current = null;
        }

        public void OpenUrl(string url) 
        {
            if (this._current == null) 
            {
                this._current = url;       
            } 
            else
            {
                this._backwardStack.Push(this._current);
                this._current = url;
                this._forwardStack = [];

            }
        }

        public void Back()
        {
            if (this._backwardStack.Count == 0) { Console.WriteLine("Вернуться нельзя"); return; }
            
            this._forwardStack.Push(this._current);
            
            this._current = this._backwardStack.Pop();
        }


        public void Forward() 
        {
            if (this._forwardStack.Count == 0) { Console.WriteLine("Вперед нельзя"); return;  }
            this._backwardStack.Push(this._current);
            this._current = this._forwardStack.Pop();
        }

        public string? GetCurrent() { return _current;  }
    }
}
