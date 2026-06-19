using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID")]
[Table("ZRT_CRM_GRUPute")]
public partial class ZRT_CRM_GRUPute
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    public int? CodGruppo { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }
}
