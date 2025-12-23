using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.MVVM.Model
{
    public class MessageModel
    {
        public required string Username { get; set; }

        public required string Message { get; set; }

        public required string UsernameColor { get; set; }

        public required string ImageSource { get; set; }

        public DateTime Time {  get; set; }

        public bool IsNativeOrigin { get; set; }

        public bool? FirstMessage { get; set; }
    }
}
