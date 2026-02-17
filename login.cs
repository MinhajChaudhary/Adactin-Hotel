using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alkatin_Hotel
{
    internal class login : baseclass
    {
      
        By Username = By.Id("username");
        By pass = By.Id("password");
        By Url = By.Id("url");
        By button = By.ClassName("login_button");
        public void loginmethod(string url, string username, string password)
          {
            getdriver();
            driver.Url = url;
            driver.FindElement(Username).SendKeys(username);
            driver.FindElement(pass).SendKeys(password);
            driver.FindElement(button).Click();
        }


    }
}
