using Xunit;

namespace OldPhoneChallenge.Tests
{
    public class OldPhonePadTests
    {

        public void ShouldReturnE_WhenInputIs33Hash()
        {
            Assert.Equal("E", KeyPadConvert.OldPhonePad("33#"));
        }

        public void ShouldReturnB_WhenInputIs227StarHash()
        {
            Assert.Equal("B", KeyPadConvert.OldPhonePad("227*#"));
        }

        public void ShouldReturnHELLO_WhenInputIs4433555_555666Hash()
        {
            Assert.Equal("HELLO", KeyPadConvert.OldPhonePad("4433555 555666#"));
        }

        public void ShouldReturnCorrect_WhenInputIsComplex()
        {
            Assert.Equal("TURING", KeyPadConvert.OldPhonePad("8 88777444666*664#"));
        }
    }
}
