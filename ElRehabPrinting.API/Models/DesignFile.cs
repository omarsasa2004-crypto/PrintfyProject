using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class DesignFile
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int User_Id { get; set; }
        public string Original_FileName { get; set; } = string.Empty;
        public string Stored_Path { get; set; } = string.Empty;
        public long File_Size_Bytes { get; set; }
        public string Mime_Type { get; set; } = string.Empty;
        public DateTime Uploaded_At { get; set; }
        public User Uploaded_By { get; set; }  
        public Order Order { get; set; }
    }
}
