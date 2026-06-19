using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class V_Bil_2010
{
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    public short tb_codclas { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desclas { get; set; }

    public int tb_codmast { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desmast { get; set; }

    [Column(TypeName = "money")]
    public decimal? importo { get; set; }

    [Column(TypeName = "money")]
    public decimal? dare { get; set; }

    [Column(TypeName = "money")]
    public decimal? avere { get; set; }
}
