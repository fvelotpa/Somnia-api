using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDAllert", "IDATT")]
[Table("ZRD_ASS_Allert")]
public partial class ZRD_ASS_Allert
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDAllert { get; set; }

    [Key]
    public int IDATT { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataGen { get; set; }

    public int? gg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [StringLength(60)]
    [Unicode(false)]
    public string? Oggetto { get; set; }

    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? Mail { get; set; }

    public int? Stato { get; set; }

    public int? TipoAttEs { get; set; }
}
