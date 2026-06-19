using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codrati")]
[Table("tabrati")]
public partial class tabrati
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codrati { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_desrati { get; set; } = null!;
}
