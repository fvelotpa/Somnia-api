using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID")]
[Table("ZRT_ASS_Gruppi")]
public partial class ZRT_ASS_Gruppi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? DescGruppo { get; set; }
}
