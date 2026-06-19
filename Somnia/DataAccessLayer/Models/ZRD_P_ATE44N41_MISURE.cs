using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_P_ATE44N41_MISURE")]
public partial class ZRD_P_ATE44N41_MISURE
{
    public int? ID { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? TIPO_PROVA { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? NUM_STEP { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? NOME_MISURA { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UM_MISURA { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? MISURA { get; set; }

    public int? ID_MISURA { get; set; }
}
