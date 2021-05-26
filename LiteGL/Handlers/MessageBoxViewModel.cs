using System.Windows;

namespace LiteGL.Handlers
{
    internal class MessageBoxViewModel
    {
        private readonly string v;
        private readonly object megaCTitle;

        public MessageBoxViewModel(string v, object megaCTitle)
        {
            this.v = v;
            this.megaCTitle = megaCTitle;
        }

        public MessageBoxImage Image { get; set; }
    }
}