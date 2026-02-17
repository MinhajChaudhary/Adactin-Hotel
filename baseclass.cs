using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alkatin_Hotel
{
    internal class baseclass
    {
        public static IWebDriver driver;

        public IWebDriver getdriver()
        {
            IWebDriver chromedriver = new ChromeDriver();
            driver = chromedriver;
            return driver;
        }
    }
}
