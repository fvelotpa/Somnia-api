using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDACTR", "CODCTR")]
[Table("ZRD_CQ_ANAGCTR")]
[Index("CODCTR", Name = "AK_CODCTR", IsUnique = true)]
public partial class ZRD_CQ_ANAGCTR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDACTR { get; set; }

    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string CODCTR { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? Descrizione { get; set; }

    public int? Tipo { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? DescLing { get; set; }
}
