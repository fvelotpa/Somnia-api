using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Preventivi veloci - testata (CV)
/// </summary>
[PrimaryKey("cv_idprev", "codditt")]
[Table("cvpreven")]
public partial class cvpreven
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Commessa
    /// </summary>
    [Key]
    public int cv_idprev { get; set; }

    /// <summary>
    /// aperta commessa ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cv_apcomm { get; set; } = null!;

    /// <summary>
    /// N. commessa associata
    /// </summary>
    public int cv_commeca { get; set; }

    /// <summary>
    /// Cod. Cliente
    /// </summary>
    public int cv_conto { get; set; }

    /// <summary>
    /// Cod. lead (se è presente anche modulo crm o cas)
    /// </summary>
    public int cv_codlead { get; set; }

    /// <summary>
    /// Descrizione preventivo (1)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? cv_descr1 { get; set; }

    /// <summary>
    /// Descrizione preventivo (2)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? cv_descr2 { get; set; }

    /// <summary>
    /// Data apertura preventivo (emissione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cv_dtaper { get; set; }

    /// <summary>
    /// Note (altre note)
    /// </summary>
    [Unicode(false)]
    public string? cv_note { get; set; }

    /// <summary>
    /// Listino per addebito materiali
    /// </summary>
    public short cv_listmat { get; set; }

    /// <summary>
    /// Percentuale ricarico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cv_percavlav { get; set; }

    /// <summary>
    /// Cod. Settore/area
    /// </summary>
    public int cv_codseta { get; set; }

    /// <summary>
    /// Cod. area
    /// </summary>
    public short cv_codarea { get; set; }

    /// <summary>
    /// Tipo preventivo : C=a corpo, E=in economia M=misto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cv_tipopr { get; set; } = null!;

    /// <summary>
    /// rif. del richiedente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cv_riferim { get; set; }

    /// <summary>
    /// alla cortese att. di
    /// </summary>
    [Unicode(false)]
    public string? cv_ca { get; set; }

    /// <summary>
    /// descrizione consegna
    /// </summary>
    [Unicode(false)]
    public string? cv_desconsx { get; set; }

    /// <summary>
    /// modalità installazione
    /// </summary>
    [Unicode(false)]
    public string? cv_modinst { get; set; }

    /// <summary>
    /// modalità fatturazione
    /// </summary>
    [Unicode(false)]
    public string? cv_modfatt { get; set; }

    /// <summary>
    /// modlità pagamento
    /// </summary>
    [Unicode(false)]
    public string? cv_despagax { get; set; }

    /// <summary>
    /// Validità in gg. dell&apos;offerta
    /// </summary>
    public short cv_validgg { get; set; }

    /// <summary>
    /// Valore totale lordo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cv_totlordo { get; set; }

    /// <summary>
    /// % sconto sul totale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cv_scont1t { get; set; }

    /// <summary>
    /// Valore totale sconto ( a mano, anche forzato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cv_scontot { get; set; }

    /// <summary>
    /// valore netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cv_totnetto { get; set; }

    /// <summary>
    /// % iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal cv_perciva { get; set; }

    /// <summary>
    /// valore totale iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cv_ivat { get; set; }

    /// <summary>
    /// totale doc. iva compresa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal cv_totdoc { get; set; }
}
