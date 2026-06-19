using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codsetm")]
[Table("tabsetm")]
public partial class tabsetm
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codsetm { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_dessetm { get; set; } = null!;
}
