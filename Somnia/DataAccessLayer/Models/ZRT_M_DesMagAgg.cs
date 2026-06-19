using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "Magazzino")]
[Table("ZRT_M_DesMagAgg")]
public partial class ZRT_M_DesMagAgg
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int Magazzino { get; set; }

    [StringLength(80)]
    [Unicode(false)]
    public string DescMagAgg { get; set; } = null!;
}
