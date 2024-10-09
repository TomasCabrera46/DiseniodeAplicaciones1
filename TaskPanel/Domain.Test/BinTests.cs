using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using System.Collections.Generic;

namespace DomainTests
{
    [TestClass]
    public class BinTests
    {
        private Bin _bin;
        private Panel _panel;
        private PanelTask _task;

        [TestInitialize]
        public void Setup()
        {
            _bin = new Bin(10); 
            _panel = new Panel();
            _task = new PanelTask();
        }
        
        
       
    }
}