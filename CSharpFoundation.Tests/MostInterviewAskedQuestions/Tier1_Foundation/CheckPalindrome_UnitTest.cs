using System;
using System.Collections.Generic;
using System.Text;
using CSharpFoundation.Problems.Tier1_Foundation;

namespace CSharpFoundation.Tests.MostInterviewAskedQuestions.Tier1_Foundation
{
    public class CheckPalindromeUnitTest
    {
        [Fact]
        public void TestPalindromeChecker()
        {
            // Arrange
            var palindromeWord = "racecar";
            var expected = true;
            // Act
            var actual = CheckPalindrome.PalindromeChecker(palindromeWord);
            // Assert
            Assert.Equal(expected, actual);
        }
    }
}
