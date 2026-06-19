using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "sa_codpuna", "sa_codpunt", "sa_codista", "sa_conto")]
[Table("TTSSPA")]
public partial class TTSSPA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. punto/attività (anaditasd)
    /// </summary>
    [Key]
    public short sa_codpuna { get; set; }

    /// <summary>
    /// cod. punto (cod. di anazul)
    /// </summary>
    [Key]
    public int sa_codpunt { get; set; }

    /// <summary>
    /// cod. attività (tabista)
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string sa_codista { get; set; } = null!;

    /// <summary>
    /// cod conto composto completo ( per join con anagra, se necessario)
    /// </summary>
    [Key]
    public int sa_conto { get; set; }

    /// <summary>
    /// Sez. di bilancio 1=stato patrim. 2=conto economico 3=conti d&apos;ordine 4 = conti riepilogativi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sa_sezbil { get; set; }

    /// <summary>
    /// cod mastro da an_codmast  (per join con tabmast, se necessario in stampa)
    /// </summary>
    public int sa_codmast { get; set; }

    /// <summary>
    /// descr del conto,
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sa_descr { get; set; }

    /// <summary>
    /// saldo periodo principale (negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sa_saldo { get; set; }

    /// <summary>
    /// saldo periodo confronto (negativo se saldo avere)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal sa_saldop { get; set; }

    /// <summary>
    /// cod. p.dei conti
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string sa_codpcon { get; set; } = null!;

    /// <summary>
    /// solo per join in stampa
    /// </summary>
    public short sa_escomp { get; set; }

    /// <summary>
    /// solo per join in stampa, cod es. precedente, se richiesto
    /// </summary>
    public short sa_escompp { get; set; }
}
