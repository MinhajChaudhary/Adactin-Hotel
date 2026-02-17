using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace Alkatin_Hotel
{
    internal class Searchhotel :baseclass
    {
        By dd_location = By.Id("location");
        By dd_hotel = By.Id("hotels");
        By dd_roomtype = By.Id("room_type");
        By noofrooms = By.Id("room_nos");
        By checkindate = By.Id("datepick_in");
        By checkoutdate = By.Id("datepick_out");
        By adultperroom = By.Id("adult_room");
        By childerperroom = By.Id("child_room");
        By search = By.Id("Submit");
        By reset = By.Id("Reset");

        public void searchhotelmethod(string location, string hotel, string roomtype, string noofrooms, string checkindate, string checkoutdate, string adultperroom, string childerperroom)
        {
            driver.FindElement(dd_location).SendKeys(location);
            driver.FindElement(dd_hotel).SendKeys(hotel);
            driver.FindElement(dd_roomtype).SendKeys(roomtype);
            driver.FindElement(this.noofrooms).SendKeys(noofrooms);
            driver.FindElement(this.checkindate).SendKeys(checkindate);
            driver.FindElement(this.checkoutdate).SendKeys(checkoutdate);
            driver.FindElement(this.adultperroom).SendKeys(adultperroom);
            driver.FindElement(this.childerperroom).SendKeys(childerperroom);
            driver.FindElement(search).Click();
        }

        public void resetmethod()
        {
            driver.FindElement(reset).Click();
        }
    }
}
