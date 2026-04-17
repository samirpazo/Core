namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnReasonForLivelihood
    {
        /*RflID	INT IDENTITY(1,1) PRIMARY KEY,
TypeAdmonition	TINYINT NOT NULL,
RflDescription	VARCHAR(128),
SecStatus		TINYINT,
[SecCreate] [datetime] NULL,
[SecUpdate] [datetime] NULL,
[UsrCreateID] [int] NULL,
[UsrUpdateID] [int] NULL,*/

        public int RflID { get; set; }
        public byte TypeAdmonition { get; set; }
        public string RflDescription { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
