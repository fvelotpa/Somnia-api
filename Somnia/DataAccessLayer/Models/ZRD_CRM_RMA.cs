using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "anno", "ID")]
[Table("ZRD_CRM_RMA")]
public partial class ZRD_CRM_RMA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int anno { get; set; }

    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CodModello { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Modello { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Matricola { get; set; }

    [Unicode(false)]
    public string? difetto { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? statoRMA { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataCre { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataIn { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataOut { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ultagg { get; set; }

    public int? codAtt { get; set; }

    public int? Codlead { get; set; }
}
