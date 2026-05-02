using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlaywrightFramework.objectData.objects
{
    public class PracticeFormObject : InputObject
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }
        public string Gender { get; private set; }
        public string Mobile { get; private set; }
        public string DateOfBirth { get; set; }
        public string Subjects { get; private set; }
        public string Hobbies { get; private set; }
        public string Address { get; private set; }
        public string State { get; private set; }
        public string City { get; private set; }

        public PracticeFormObject(Dictionary<string, string> hash)
        {
            PopulateObjectAsync(hash).Wait();
            PrepareDateOfBirth().Wait();
        }

        private async Task PrepareDateOfBirth()
        {
            DateOfBirth = await Task.Run(() => DateTime.Now.ToString("dd MMMM,yyyy"));
        }
    }
}
