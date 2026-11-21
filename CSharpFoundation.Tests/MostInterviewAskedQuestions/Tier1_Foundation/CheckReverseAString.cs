using CSharpFoundation.Problems.Tier1_Foundation;

namespace CSharpFoundation.Tests.MostInterviewAskedQuestions.Tier1_Foundation;


public class CheckReverseAString
{
    [Fact]
    public void TestReverseAString()
    {
        //Arrange
        var word = "Apple is good";
        //Act
        var reversedWord = ReverseAString.ReturnReverseString("doog si elppA");
        //Assert
        Assert.Equal(reversedWord,word);
    }
}