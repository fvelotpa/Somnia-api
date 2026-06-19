using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("tabatec_no")]
public partial class tabatec_no
{
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string tb_codatec { get; set; } = null!;

    [StringLength(128)]
    [Unicode(false)]
    public string? tb_desatec { get; set; }

    public short tb_tipoques { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codques { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? tb_codstse { get; set; }

    public short tb_annoatss { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? tb_codstsp { get; set; }

    public short tb_annoatsp { get; set; }
}
