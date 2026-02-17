using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alkatin_Hotel
{
    internal class Bookahotel : baseclass
    {
        By fn = By.Id("first_name");
        By ln = By.Id("last_name");
        By address = By.Id("address");
        By crcard = By.Id("cc_num");
        By ccrtype = By.Id("cc_type");
        By exp = By.ClassName("select_combobox2");
        By expy = By.Id("cc_exp_year");
        By cvv = By.Id("cc_cvv");
        By book = By.Id("book_now");
        By cancel = By.Id("cancel");

        public void bookhotelmethod(string fn, string ln, string address, string crcard, string ccrtype, string exp, string expy, string cvv)
        {
            driver.FindElement(this.fn).SendKeys(fn);
            driver.FindElement(this.ln).SendKeys(ln);
            driver.FindElement(this.address).SendKeys(address);
            driver.FindElement(this.crcard).SendKeys(crcard);
            driver.FindElement(this.ccrtype).SendKeys(ccrtype);
            driver.FindElement(this.exp).SendKeys(exp);
            driver.FindElement(this.expy).SendKeys(expy);
            driver.FindElement(this.cvv).SendKeys(cvv);
            driver.FindElement(book).Click();
        }
    }
}
