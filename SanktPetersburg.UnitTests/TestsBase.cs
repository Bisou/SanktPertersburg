using Ploeh.AutoFixture;
using Ploeh.AutoFixture.AutoFakeItEasy;

namespace SanktPetersburg.UnitTests
{
    public class TestsBase
    {
        protected IFixture fixture;

        public TestsBase()
        {
            fixture = new Fixture().Customize(new AutoFakeItEasyCustomization());
        }
    }
}