using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChatApp.MVVM.Model
{
    public class ContactModel
    {
        public required string Username { get; set; }

        public required string ImageSource { get; set; }

        public ObservableCollection<MessageModel> Messages { get; set; } = new ObservableCollection<MessageModel>();

        public string LastMessage => Messages.Any() ? Messages.Last().Message : string.Empty;
    }
}
