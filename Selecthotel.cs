using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alkatin_Hotel
{
    internal class Selecthotel : baseclass
    {
        By button = By.Id("radiobutton_0");
        By continuebutton = By.Id("continue");
        By cancelbtn = By.Id("cancel");


        public void selecthotelmethod()
        {
            driver.FindElement(button).Click();
            driver.FindElement(continuebutton).Click();
        }

        public void cancelmethod()
        {
            driver.FindElement(button).Click();
            driver.FindElement(cancelbtn).Click();
        }
    }
}