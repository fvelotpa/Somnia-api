using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Soluzione (SS)
/// </summary>
[PrimaryKey("so_codsolu", "codditt")]
[Table("sssoluz")]
public partial class sssoluz
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id soluzione (long)
    /// </summary>
    [Key]
    public int so_codsolu { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha inserito la soluzione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? so_opnome { get; set; }

    /// <summary>
    /// cod. organig di chi ha inserito la soluzione
    /// </summary>
    public int so_codorga { get; set; }

    /// <summary>
    /// Descrizione breve della soluzione
    /// </summary>
    [Unicode(false)]
    public string so_destito { get; set; } = null!;

    /// <summary>
    /// descrizione soluzione estesa (incorpora anche il campo &apos;problema&apos;della vecchia gestione faq)
    /// </summary>
    [Unicode(false)]
    public string? so_dessolu { get; set; }

    /// <summary>
    /// data pubblicazione articolo-soluzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? so_datpubb { get; set; }

    /// <summary>
    /// Tipo visibilità : P=pubblico X=privato O=obsoleto (per def privato) (erdeitato da tb_status)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string so_visibil { get; set; } = null!;

    /// <summary>
    /// Obsoleto S/N [non si usa]
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string so_obsoleto { get; set; } = null!;

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string so_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. area applicativa (obblig, combo)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string so_codssaa { get; set; } = null!;

    /// <summary>
    /// cod. modulo (non obblig)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string so_codssmo { get; set; } = null!;

    /// <summary>
    /// Nome del programma (o voce di menù) (testo libero, al momento)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? so_nomprog { get; set; }

    /// <summary>
    /// tipo soluzione : G=generica P=prop. implem I=implementata R=risolta  L=limite [obsolete:  A=anom. da verificare V=verificata N=non verificata]
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string so_tipart { get; set; } = null!;

    /// <summary>
    /// id release (es. 14.00 , N2009, ecc) in cui è stato implementato o risolto (tipart = I o R )
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string so_codssreim { get; set; } = null!;

    /// <summary>
    /// id sottorelease (es. SP1 )  in cui è stato implementato o risolto (tipart = I o R )
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string so_codsssrim { get; set; } = null!;

    /// <summary>
    /// id postfix (es.1, 2  )  in cui è stato implementato o risolto
    /// </summary>
    public short so_pfxim { get; set; }

    /// <summary>
    /// data inserim./apertura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime so_datins { get; set; }

    /// <summary>
    /// ora ins. (hh,dd)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_orains { get; set; }
}
