using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PCSMS
{
    public class UnitOfWork : IDisposable
    {
        PCSMS_1Entities db = new PCSMS_1Entities();
        PBASE_1Entities1 db2 = new PBASE_1Entities1();


        private Utility _utility;
        public Utility Utility { get 
            {

                if (_utility==null)
                {
                    
 
                    _utility = new Utility(db, db2);
                }
                return _utility;
            }
        }



        private MainServices _mainServices;
        public MainServices MainServices
        {
            get
            {
                if (_mainServices==null)
                {
                    _mainServices = new MainServices(db);
                }
                return _mainServices;
            }
        }


        private AttachServices _attachServices;
        public AttachServices AttachServices
        {
            get
            {
                if (_attachServices == null)
                {
                    _attachServices = new AttachServices(db);
                }
                return _attachServices;
            }
        }


        private PersonRepository _personrepository;
        public PersonRepository PersonRepository
        {
            get
            {
                if (_personrepository == null)
                {
                    _personrepository = new PersonRepository(db2);
                }

                return _personrepository;
            }
        }



        private PriorityServices _priorityServices;
        public PriorityServices PriorityServices
        {
            get
            {
                if (_priorityServices == null)
                {
                    _priorityServices = new PriorityServices(db);
                }
                return _priorityServices;
            }
        }


        private TitleServices _titleservices;
        public TitleServices TitleServices
        {
            get
            {
                if (_titleservices == null)
                {
                    _titleservices = new TitleServices(db);
                }
                return _titleservices;
            }
        }


        public void Dispose()
        {
            db.Dispose();
        }


        public void Save()
        {
            db.SaveChanges();
        }


    }
}
