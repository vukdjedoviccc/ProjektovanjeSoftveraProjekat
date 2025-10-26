using Common.Domain;

namespace Client.Forms.Session
{
    public class SessionData
    {
        private static SessionData instance;
        private static object lockObject = new object();

        public Zaposleni Zaposleni { get; set; }

        private SessionData()
        {

        }

        public static SessionData Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null) instance = new SessionData();

                    }
                }
                return instance;
            }
        }



    }
}
