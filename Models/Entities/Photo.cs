using System.ComponentModel.DataAnnotations.Schema;

namespace Models.Entities
{
    public class Photo
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string PublicId { get; set; }

        public string EntityId { get; set; } = string.Empty; // ID of the related entity (HotelID, RoomID, GuideID, PackageID)
        public string EntityType { get; set; } = string.Empty; // Type of entity ("Hotel", "Room", "TourGuide", "TourPackage")

        
        public Hotel? Hotel { get; set; }
        public Room? Room { get; set; }
        public TourGuide? TourGuide { get; set; }
        public TourPackage? TourPackage { get; set; }
    }
}
