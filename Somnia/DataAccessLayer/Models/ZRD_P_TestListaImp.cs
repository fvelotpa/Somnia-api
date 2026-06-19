using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("IDT", "codditt")]
[Table("ZRD_P_TestListaImp")]
public partial class ZRD_P_TestListaImp
{
    [Key]
    public int IDT { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [StringLength(13)]
    [Unicode(false)]
    public string? barcode { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataElab { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Utente { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FL { get; set; }
}
