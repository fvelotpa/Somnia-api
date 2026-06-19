using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Richieste Risorse (CADC)
/// </summary>
[PrimaryKey("ql_progr", "codditt")]
[Index("ql_codcope", Name = "richris_keycin")]
[Index("ql_codcopeco", Name = "richris_ql_codcope")]
public partial class richri
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (num registrazione, indipendente dalla data di richiesta
    /// </summary>
    [Key]
    public int ql_progr { get; set; }

    /// <summary>
    /// Data richiesta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ql_datrich { get; set; }

    /// <summary>
    /// Nome operatore che richiede
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ql_opnome { get; set; }

    /// <summary>
    /// cod. organizz. della persona che richiede
    /// </summary>
    public int ql_codorgad { get; set; }

    /// <summary>
    /// Cod. centro CA destinatario/beneficiario della risorsa  (di colui che chiede la risorsa)
    /// </summary>
    public short ql_codcenad { get; set; }

    /// <summary>
    /// cod. organzz. a cui la richiesta è indirizzata
    /// </summary>
    public int ql_codorgaorig { get; set; }

    /// <summary>
    /// Cod. centro di origine della risorsa richiesta
    /// </summary>
    public short ql_codcenaorig { get; set; }

    /// <summary>
    /// Tipo richiesta : P=di una persona Q=di una qualifica professionale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ql_tiporich { get; set; } = null!;

    /// <summary>
    /// Cod. qual prof richiesta
    /// </summary>
    public short ql_codqpro { get; set; }

    /// <summary>
    /// Codice Operaio richiesto
    /// </summary>
    public short ql_codcope { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM) destinazione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string ql_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (DIM) destin
    /// </summary>
    public int ql_commeca { get; set; }

    /// <summary>
    /// Sottocommessa dest
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ql_subcommeca { get; set; } = null!;

    /// <summary>
    /// cod. wbs (DIM) dest
    /// </summary>
    public int ql_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM) dest
    /// </summary>
    public short ql_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM) dest
    /// </summary>
    public int ql_codstab { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ql_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short ql_fase { get; set; }

    /// <summary>
    /// cod. cliente (DIM)
    /// </summary>
    public int ql_codcli { get; set; }

    /// <summary>
    /// Unità di misura (HR./MIN/GG.)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ql_unmis { get; set; } = null!;

    /// <summary>
    /// Quantità DA in formato hh,dd (per le somme)  richiesta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_quantda { get; set; }

    /// <summary>
    /// Quantità DA in formato hh,mm (quello inputato a video)  richiesta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_quanthhmm { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ql_importoda { get; set; }

    /// <summary>
    /// Note della richiesta
    /// </summary>
    [Unicode(false)]
    public string? ql_note { get; set; }

    /// <summary>
    /// Cod. Lavorazione
    /// </summary>
    public short ql_codlavo { get; set; }

    /// <summary>
    /// Dalle ore (hh,mm) richiesta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_daore { get; set; }

    /// <summary>
    /// Alle ore (hh,mm)  richiesta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_aore { get; set; }

    /// <summary>
    /// Tipo ore manod. (N=Normali, S=Straord, F=Fest, O=Notturni, G=nott./Festivi, H=ferie I=infortuni  M=malatt P=permessi X=extra-straord Y=str.fest  Q=nott.30 T=straord.25 U=straord.nott.50 V=straord nott.fest75)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ql_tipore { get; set; } = null!;

    /// <summary>
    /// Richiesta autorizzata S/N/R R=respinta autorizzazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ql_autorizz { get; set; } = null!;

    /// <summary>
    /// Cod. organizz. dell&apos;autorizzatore
    /// </summary>
    public int ql_codorgaaut { get; set; }

    /// <summary>
    /// Data richeista esecuzione lavoro
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ql_dataesec { get; set; }

    /// <summary>
    /// Data massima per  esecuzione lavoro (scadenza)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ql_datamax { get; set; }

    /// <summary>
    /// Data autorizz.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ql_dataaut { get; set; }

    /// <summary>
    /// Data risposta
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ql_datarisp { get; set; }

    /// <summary>
    /// Status : R=Richiesta A=accettata X=rifiutata V=rinviata con note
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ql_status { get; set; } = null!;

    /// <summary>
    /// Note rinvio/accettazione/rifiuto/accettazione
    /// </summary>
    [Unicode(false)]
    public string? ql_noterinvacc { get; set; }

    /// <summary>
    /// Data confermata per esecuione lavoro
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ql_dataconf { get; set; }

    /// <summary>
    /// Dalle ore (hh,mm) formata per la esecuzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_daoreconf { get; set; }

    /// <summary>
    /// Quantità DA in formato hh,mm confermata per la esecuzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ql_quanthhco { get; set; }

    /// <summary>
    /// Codice Operaio confermato
    /// </summary>
    public short ql_codcopeco { get; set; }
}
