using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "codditt", "tipork", "anno", "serie")]
[Table("ZR_NUMERATORI")]
public partial class ZR_NUMERATORI
{
    [Key]
    public int ID { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string tipork { get; set; } = null!;

    [Key]
    public short anno { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string serie { get; set; } = null!;

    public int? numdoc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? datamod { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    public int? IdDoc { get; set; }
}
