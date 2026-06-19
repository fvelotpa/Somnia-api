using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDGRA")]
[Table("ZRD_CQ_GRAVITA")]
public partial class ZRD_CQ_GRAVITum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDGRA { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? colore { get; set; }
}
