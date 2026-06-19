using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "cch_codchia", "cch_valchia", "codditt")]
[Table("TTCOMPCHI")]
public partial class TTCOMPCHI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cch_codchia { get; set; } = null!;

    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string cch_valchia { get; set; } = null!;
}
