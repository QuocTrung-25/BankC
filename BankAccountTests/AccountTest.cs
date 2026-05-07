using Bank;
using NUnit.Framework;

namespace BankAccountTests
{
    [TestFixture]

    public class AccountTest 
    {
        
        [SetUp]
        public void Setup()
        {

        }

        [Test]
        public void Debit_WithValidAmount_UpdatesBalance()
        {
            double beginningBalance = 11.99;
            double debitAmount = 4.55;
            double expected = 7.44;

            BankAccount account = new BankAccount("Test", beginningBalance);

            account.Debit(debitAmount);

            double actual = account.Balance;

            Assert.That(actual, Is.EqualTo(expected).Within(0.001));
        }

        //Test rút tiền âm
        [Test]
        public void Debit_WhenAmountIsLessThanZero_ShouldThrowException()
        {
            BankAccount account = new BankAccount("Test", 11.99);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                account.Debit(-100)
            );
        }

        //Test rút quá số dư
        [Test]
        public void Debit_WhenAmountExceedsBalance_ShouldThrowException()
        {
            BankAccount account = new BankAccount("Test", 11.99);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                account.Debit(100)
            );
        }
    }
}
