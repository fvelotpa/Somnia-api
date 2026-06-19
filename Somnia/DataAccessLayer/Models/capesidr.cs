using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ribaltamenti,dati attribuiti dopo il ribaltamento (movimenti)
/// </summary>
[Table("capesidr")]
[Index("pd_codcenaori", Name = "capesidr_bu_codcena")]
[Index("pd_codcfam", Name = "capesidr_keyqua")]
[Index("pd_commeca", Name = "capesidr_keysec")]
[Index("pd_codcena", Name = "capesidr_keyter")]
[Index("pd_riga", Name = "capesidr_pbr_riga")]
[Index("pd_anno", Name = "capesidr_pd_anno")]
[Index("pd_codcli", Name = "capesidr_pd_commeca")]
[Index("pd_escomp", Name = "capesidr_pd_escomp")]
[Index("pd_mese", Name = "capesidr_pd_mese")]
public partial class capesidr
{
    /// <summary>
    /// (DIM)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (contatore )
    /// </summary>
    [Key]
    public int pd_progr { get; set; }

    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    public short pd_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pd_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregazione budget (tabdica)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string pd_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo o commessa, ecc del modello/schema , destinataria dei costi (cioè che contiene i costi s caricati)
    /// </summary>
    public short pd_codtcdc { get; set; }

    /// <summary>
    /// Esercizio gruppo
    /// </summary>
    public short pd_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    public short pd_rev { get; set; }

    /// <summary>
    /// Riga  (riga del schema budget che contiene i costi scaricati )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pd_riga { get; set; }

    /// <summary>
    /// cod. driver utilizzato per il ribaltamento (driver usatoper lo scarico dei costi)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string pd_coddriv { get; set; } = null!;

    /// <summary>
    /// Esercizio
    /// </summary>
    public short pd_escomp { get; set; }

    /// <summary>
    /// anno di definiz. del budge
    /// </summary>
    public short pd_anno { get; set; }

    /// <summary>
    /// mese di definiz. del budget (per il 1.o trimestre è 3)
    /// </summary>
    public short pd_mese { get; set; }

    /// <summary>
    /// Cod. Centro origine (da cacoefcdc.)
    /// </summary>
    public short pd_codcenaori { get; set; }

    /// <summary>
    /// Val cod. aggregaz. budget (tabdicv)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string pd_coddicv { get; set; } = null!;

    /// <summary>
    /// Commessa destinazione
    /// </summary>
    public int pd_commeca { get; set; }

    /// <summary>
    /// Cod. Centro destinazione
    /// </summary>
    public short pd_codcena { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short pd_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int pd_codstab { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pd_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. cliente
    /// </summary>
    public int pd_codcli { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string pd_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short pd_fase { get; set; }

    /// <summary>
    /// tipo di rk : B=a budget, C=a consuntivo (K)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pd_budcons { get; set; } = null!;

    /// <summary>
    /// qta ripartita inputabile
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pd_qtarip { get; set; }

    /// <summary>
    /// valore ripartito inputabile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pd_valrip { get; set; }

    /// <summary>
    /// è il coeff. utilizzato (somma dei costi del driver di partenza diviso la somma dei param destinatari) (es. 1,5 euro a mq)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pd_coefrip { get; set; }

    /// <summary>
    /// è il valore per cui è moltiplicato il coreff. utilizato (cioè il parametro dell&apos;oggetto destinatario) (es. MQ/teste del centro destinatario)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pd_pesoutil { get; set; }

    /// <summary>
    /// cacoefcdc.coe_progr
    /// </summary>
    public int pd_coefprogr { get; set; }

    /// <summary>
    /// Cod. conto CA
    /// </summary>
    public int pd_conto { get; set; }
}
