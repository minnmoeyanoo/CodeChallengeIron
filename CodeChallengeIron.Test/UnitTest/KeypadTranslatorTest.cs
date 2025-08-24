using CodeChallengeIron.Business;
using Xunit;

namespace CodeChallegeIron.Test.UnitTest
{
    public class KeypadTranslatorTest
    {
        [Fact]
        public void NormalCase()
        {
            string input = "222#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("C", output);
        }

        [Fact]
        public void SpacebarWithSameNumberCase()
        {
            string input = "222 2#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("CA", output);
        }

        [Fact]
        public void SpacebarWithDifferentNumberCase()
        {
            string input = "222 3#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("CD", output);
        }

        [Fact]
        public void BackspaceNormalCase()
        {
            string input = "2223*#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("C", output);
        }

        [Fact]
        public void BackspaceWithSpacebarCase()
        {
            string input = "2223 *#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("C", output);
        }

        [Fact]
        public void RealSpacebarWithSpacebarCase()
        {
            string input = "4433555 5556660966677755531#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("HELLO WORLD!", output);
        }

        [Fact]
        public void TheLastCaseFromInstruction()
        {
            string input = "8 88777444666*664#";
            string output = KeypadTranslator.OldPhonePad(input);
            Assert.Equal("TURING", output);
        }
    }
}
