using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazioni Clienti/tipi bolle-fatture
/// </summary>
[PrimaryKey("ctp_conto", "ctp_codtpbf", "codditt")]
[Table("clitipb")]
public partial class clitipb
{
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

    /// <summary>
    /// codice di tabnote per piede ordini
    /// </summary>
    public int ctp_codnotaor { get; set; }

    /// <summary>
    /// codice di tabnote per piede documenti di magazzino di consegna
    /// </summary>
    public int ctp_codnotacons { get; set; }

    /// <summary>
    /// codice di tabnote per piede documenti fatture immediate/differite
    /// </summary>
    public int ctp_codnotafat { get; set; }
}
