using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRD_P_ATE44N41_ELENCO")]
public partial class ZRD_P_ATE44N41_ELENCO
{
    [Key]
    public int ID { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? CODICE { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ESITO { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? DATA { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? ORA { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? DESCRIZ { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LOT { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? SN { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ATE_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? COD_ERRORE { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? DES_ERRORE { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? COLLAUDATORE { get; set; }
}
