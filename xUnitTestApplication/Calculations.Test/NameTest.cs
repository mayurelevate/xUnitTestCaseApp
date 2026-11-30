using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Calculations.Test
{
    public class NameTest
    {
        [Fact]
        public void MakeFullName_GivenFirstNameLastName_ReturnsFullName()
        {
            var names = new Names();
            var full_name = names.MakeFullName("Robat", "Alex");
            Assert.Equal("robat alex", full_name,ignoreCase:true);
        }

        [Fact]
        public void MakeFullName_GivenFirstNameLastName_Exists()
        {
            var names = new Names();
            var full_name = names.MakeFullName("Robat", "Alex");
            Assert.Contains("robat", full_name, StringComparison.InvariantCultureIgnoreCase);
        }

        [Fact]
        public  void MakeFullName_BeginsWithFirstName()
        {
            var names = new Names();
            var full_name = names.MakeFullName("Robat","Alex");
            Assert.StartsWith("robat", full_name, StringComparison.InvariantCultureIgnoreCase);
        }


        [Fact]
        public void MakeFullName_GivenFirstNameLastName_MatchRegex()
        {
            var names = new Names();
            var full_name = names.MakeFullName("Robat", "Alex");
            Assert.Matches("[A-Z]{1}[a-z]+ [A-Z]{1}[a-z]+", full_name);
        }


        [Fact]
        public void MakeFullName_GivenMethodNotCalled_NickNameMustBeNull()
        {
            var names = new NName();
            Assert.Null(names.NickName);

            var full_name = names.NickNameFullName("Robat", "Alex");
            Assert.NotNull(names.NickName);

            Assert.True(!String.IsNullOrEmpty(names.NickName));
            Assert.StartsWith("R", full_name);
            




        }
    }
}
