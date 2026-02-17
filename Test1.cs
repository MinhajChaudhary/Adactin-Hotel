using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Alkatin_Hotel
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void validLogincase001()
        {
            login loginobj = new login();
            loginobj.loginmethod("https://adactinhotelapp.com/", "administrator'#", "12345");
            string text = baseclass.driver.FindElement(By.ClassName("welcome_menu")).Text;
            Assert.AreEqual("Welcome to Adactin Group of Hotels", text);
            baseclass.driver.Close();
        }

        [TestMethod]
        public void invalidLogincase001()
        {
            login loginobj = new login();
            loginobj.loginmethod("https://adactinhotelapp.com/", "abc", "12345");
            string text = baseclass.driver.FindElement(By.ClassName("auth_error")).Text;
            Assert.AreEqual("Invalid Login details or Your Password might have expired. Click here to reset your password", text);
            baseclass.driver.Close();
        }

        [TestMethod]
        public void searchHotelcase001()
        {
            login loginobj = new login();
            loginobj.loginmethod("https://adactinhotelapp.com/", "administrator'#", "12345");
            Searchhotel searchhotelobj = new Searchhotel();
            searchhotelobj.searchhotelmethod("Sydney", "Hotel Creek", "Standard", "1 - One", "12/12/2023", "13/12/2023", "0 - None", "Search");
            string text = baseclass.driver.FindElement(By.ClassName("login_title")).Text;
            Assert.AreEqual("Select Hotel", text);
            baseclass.driver.Close();

        }

        [TestMethod]
        public void selectHotelcase001()
        {
            login loginobj = new login();
            loginobj.loginmethod("https://adactinhotelapp.com/", "administrator'#", "12345");
            Searchhotel searchhotelobj = new Searchhotel();
            searchhotelobj.searchhotelmethod("Sydney", "Hotel Creek", "Standard", "1 - One", "12/12/2023", "13/12/2023", "0 - None", "Search");
            Selecthotel selecthotelobj = new Selecthotel();
            selecthotelobj.selecthotelmethod();
            string text = baseclass.driver.FindElement(By.ClassName("login_title")).Text;
            Assert.AreEqual("Book A Hotel", text);
            baseclass.driver.Close();

        }
        [TestMethod]
        public void bookHotelcase001()
        {
            login loginobj = new login();
            loginobj.loginmethod("https://adactinhotelapp.com/", "administrator'#", "12345");
            Searchhotel searchhotelobj = new Searchhotel();
            searchhotelobj.searchhotelmethod("Sydney", "Hotel Creek", "Standard", "1 - One", "12/12/2023", "13/12/2023", "0 - None", "Search");
            Selecthotel selecthotelobj = new Selecthotel();
            selecthotelobj.selecthotelmethod();
            Bookahotel bookahotelobj = new Bookahotel();
            bookahotelobj.bookhotelmethod("abc", "xyz", "no 123, abc street, xyz city", "1234567890123456", "VISA", "December", "2024", "123");
            string text = baseclass.driver.FindElement(By.ClassName("login_title")).Text;
            Assert.AreEqual("Booking Confirmation", text);
            baseclass.driver.Close();
        }
    }
}