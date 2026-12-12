using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp2
{
    public abstract class WaterRequest
    {
        private string _id;
        private string _houseId;
        private string _userId;
        private string _owner;
        private string _address;
        private int _members;

        public string Id
        {
            get { return _id; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Id is required"); _id = value; }
        }

        public string HouseId
        {
            get { return _houseId; }
            set { if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("HouseId is required"); _houseId = value; }
        }

        public string UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string Owner
        {
            get { return _owner; }
            set { _owner = value; }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public int Members
        {
            get { return _members; }
            set { if (value < 0) throw new ArgumentOutOfRangeException("Members", "Members cannot be negative"); _members = value; }
        }

        public string ScheduleId { get; set; }
        public string DeliveryDate { get; set; }
        public string Status { get; set; }
        public string Info { get; set; }
        public string DateRequested { get; set; }
        public string DateDelivered { get; set; }

        protected WaterRequest() : this("W0000", "H0000", "C0000", 0)
        {
        }

        protected WaterRequest(string id, string houseId, string userId, int members)
        {
            Id = id;
            HouseId = houseId;
            UserId = userId;
            Members = members;
            Status = "Pending";
            Info = "-";
            ScheduleId = "-";
            DeliveryDate = "-";
            DateRequested = DateTime.Today.ToString("yyyy-MM-dd");
            DateDelivered = "-";
        }

        public abstract int WaterAmount();

        public virtual string Summary()
        {
            return Id + " | " + HouseId + " | " + Members + " members | " + WaterAmount() + " L | " + Status;
        }

        public string ToRow()
        {
            return string.Join(",", Id, HouseId, UserId, Owner, Address,
                Members.ToString(), WaterAmount().ToString(), ScheduleId, DeliveryDate,
                Status, Info, DateRequested, DateDelivered);
        }
    }

    public class HouseholdWaterRequest : WaterRequest
    {
        public HouseholdWaterRequest(string id, string houseId, string userId, int members)
            : base(id, houseId, userId, members)
        {
        }

        public override int WaterAmount()
        {
            return Members * 20 * 7;
        }

        public override string Summary()
        {
            return "Household -> " + base.Summary();
        }
    }

    public class InvalidRequestException : Exception
    {
        public InvalidRequestException(string message) : base(message)
        {
        }
    }

    public static class WaterRequestStore
    {
        private static List<WaterRequest> _requests = new List<WaterRequest>();
        private static Dictionary<string, WaterRequest> _byId = new Dictionary<string, WaterRequest>();

        public static IReadOnlyList<WaterRequest> All
        {
            get { return _requests; }
        }

        private static string Field(string[] parts, int index)
        {
            return index < parts.Length ? parts[index] : "-";
        }

        public static void Load()
        {
            _requests.Clear();
            _byId.Clear();
            try
            {
                if (!File.Exists("WaterDelivery.txt")) return;
                foreach (string line in File.ReadAllLines("WaterDelivery.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split(',');
                    if (p.Length < 11) throw new InvalidRequestException("Bad water row: " + line);

                    int members;
                    int.TryParse(p[5], out members);

                    WaterRequest r = new HouseholdWaterRequest(p[0], p[1], p[2], members);
                    r.Owner = p[3];
                    r.Address = p[4];
                    r.ScheduleId = p[7];
                    r.DeliveryDate = p[8];
                    r.Status = p[9];
                    r.Info = p[10];
                    r.DateRequested = Field(p, 11);
                    r.DateDelivered = Field(p, 12);

                    _requests.Add(r);
                    _byId[r.Id] = r;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load error: " + ex.Message);
            }
        }

        public static void Save()
        {
            List<string> rows = new List<string>();
            foreach (WaterRequest r in _requests) rows.Add(r.ToRow());
            File.WriteAllLines("WaterDelivery.txt", rows);
        }

        public static void Add(WaterRequest request)
        {
            _requests.Add(request);
            _byId[request.Id] = request;
        }

        public static WaterRequest Get(string id)
        {
            return _byId.ContainsKey(id) ? _byId[id] : null;
        }
    }
}
