using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codmcon")]
[Table("tabmcon")]
public partial class tabmcon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public short tb_codmcon { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string tb_desmcon { get; set; } = null!;
}
