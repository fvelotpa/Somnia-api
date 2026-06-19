using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ctp_conto", "ctp_codtpbf", "codditt")]
[Table("TTCLITIPB")]
public partial class TTCLITIPB
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. cliente
    /// </summary>
    [Key]
    public int ctp_conto { get; set; }

    /// <summary>
    /// Cod. tipo b.f.
    /// </summary>
    [Key]
    public short ctp_codtpbf { get; set; }

    /// <summary>
    /// Cod. pagamento
    /// </summary>
    public short ctp_codpaga { get; set; }

    /// <summary>
    /// Mese escluso 1
    /// </summary>
    public short ctp_mesees1 { get; set; }

    /// <summary>
    /// Mese escluso 2
    /// </summary>
    public short ctp_mesees2 { get; set; }

    /// <summary>
    /// Giorno fisso pagamento
    /// </summary>
    public short ctp_giofiss { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ctp_descr1 { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ctp_destpbf { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ctp_despaga { get; set; }
}
