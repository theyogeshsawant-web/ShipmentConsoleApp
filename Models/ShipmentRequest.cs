using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentSendConsole.Models
{
    public class ShipmentRequest
    {
        public string SHIPMENTID { get; set; } = string.Empty;
        public string VEHICLE { get; set; } = string.Empty;
        public string TRANS { get; set; } = string.Empty;
        public string DEPTDT { get; set; } = string.Empty;
        public string ETADT { get; set; } = string.Empty;
        public CNR CNR { get; set; } = new CNR();
        public string ORGN { get; set; } = string.Empty;
        public string DEST { get; set; } = string.Empty;
        public string CNE { get; set; } = string.Empty;
        public string LRNO { get; set; } = string.Empty;
        public string INVOICENO { get; set; } = string.Empty;
        public string CARDNO { get; set; } = string.Empty;
        public string DRVNAME { get; set; } = string.Empty;
        public string DRVNO { get; set; } = string.Empty;
        public string INVQTY { get; set; } = string.Empty;
        public string PLANTINDT { get; set; } = string.Empty;
        public string CNEPIN { get; set; } = string.Empty;
        public string SHIPTOPARTYCD { get; set; } = string.Empty;
        public string WAYBILLNO { get; set; } = string.Empty;
        public string WAYBILLVALIDITY { get; set; } = string.Empty;
    }

    public class CNR
    {
        public string label { get; set; } = string.Empty;
        public string value { get; set; } = string.Empty;
    }
}
