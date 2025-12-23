using System;
using System.Collections.ObjectModel;
using ChatApp.MVVM.Model;

namespace ChatApp.MVVM.ViewModel
{
    public class MainViewModel
    {
        public ObservableCollection<MessageModel> Messages { get; set; }
        public ObservableCollection<ContactModel> Contacts { get; set; }

        public MainViewModel()
        {
            Messages = new ObservableCollection<MessageModel>();
            Contacts = new ObservableCollection<ContactModel>();

            // Adding sample messages
            Messages.Add(new MessageModel
            {
                Username = "lyes",
                UsernameColor = "red",
                ImageSource = "pic_trulli.jpg",
                Message = "hello",
                Time = DateTime.Now,
                IsNativeOrigin = false,
                FirstMessage = true
            });

            Messages.Add(new MessageModel
            {
                Username = "Alice",
                UsernameColor = "blue",
                ImageSource = "alice.jpg",
                Message = "Hi there!",
                Time = DateTime.Now.AddMinutes(-5),
                IsNativeOrigin = true,
                FirstMessage = false
            });

            Messages.Add(new MessageModel
            {
                Username = "Bob",
                UsernameColor = "green",
                ImageSource = "bob.jpg",
                Message = "How's everyone?",
                Time = DateTime.Now.AddMinutes(-10),
                IsNativeOrigin = true,
                FirstMessage = false
            });
        }
    }
}