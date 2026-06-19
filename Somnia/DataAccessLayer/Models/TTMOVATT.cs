using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "ma_progr")]
[Table("TTMOVATT")]
public partial class TTMOVATT
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progr. attività eseguita
    /// </summary>
    [Key]
    public int ma_progr { get; set; }

    public int ma_commeca { get; set; }

    public int ma_taskprogr { get; set; }

    /// <summary>
    /// Codice voce parcellazione
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ma_codvpar { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura (VALIDI : hr / BLANK / N. )
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ma_unmis { get; set; } = null!;

    /// <summary>
    /// Descrizione articolo/riga documento
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ma_descr { get; set; }

    /// <summary>
    /// Quantita&apos;  (rif. ad u.m. principale ) es n. ore ( 1 per i rimborsi spese)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ma_quant { get; set; }

    /// <summary>
    /// Prezzo (di fatturazione) in lire iva esclusa (o importo anticipato, da fatturare omeno)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal ma_prezzo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ma_stasino { get; set; } = null!;

    public int ma_codorga { get; set; }

    /// <summary>
    /// Codice operaio  della risorsa che ha eseguito il lavoro
    /// </summary>
    public short ma_codcope { get; set; }

    public short ma_codlavo { get; set; }

    /// <summary>
    /// Note riga (no testo fattura, che è prelevato da tabvpar)
    /// </summary>
    [Unicode(false)]
    public string? ma_note { get; set; }

    /// <summary>
    /// Data ultimo agg. riga
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ma_ultagg { get; set; }

    /// <summary>
    /// Tipo riga parc. : C=compenso N=spese antic. dalle studio  K=cassa comm. S=spese generali T=spese ant. dal cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_tiporiga { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ma_tipovoce { get; set; } = null!;

    /// <summary>
    /// data eseguita attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ma_datmov { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ma_dur { get; set; }

    /// <summary>
    /// fatturato (emessa fattura def.) C/S (come mo_flevas) S=si, C=no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_flevas { get; set; } = null!;

    /// <summary>
    /// cod. cliente
    /// </summary>
    public int ma_conto { get; set; }

    /// <summary>
    /// cod. ditta cliente (per contab. fatt. come fatt. acquisto)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string ma_dittcli { get; set; } = null!;

    /// <summary>
    /// Da contratto (S/N) (se S , allora raggruppato in unica riga al momento della parcellaz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_dacontr { get; set; } = null!;

    /// <summary>
    /// emesso avv. di parcella  C/S  S=si, C=no
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_flevasap { get; set; } = null!;

    /// <summary>
    /// Tipo Documento (avv. parc)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_tiporkap { get; set; } = null!;

    /// <summary>
    /// Anno (avv. parc)
    /// </summary>
    public short ma_annoap { get; set; }

    /// <summary>
    /// Serie documento (avv. parc)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ma_serieap { get; set; } = null!;

    /// <summary>
    /// Numero documento (avv. parc)
    /// </summary>
    public int ma_numdocap { get; set; }

    /// <summary>
    /// Riga documento (avv. parc)
    /// </summary>
    public int ma_rigaap { get; set; }

    /// <summary>
    /// Tipo Documento(fattura/parc)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ma_tiporkf { get; set; } = null!;

    /// <summary>
    /// Anno(fattura/parc)
    /// </summary>
    public short ma_annof { get; set; }

    /// <summary>
    /// Serie documento(fattura/parc)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ma_serief { get; set; } = null!;

    /// <summary>
    /// Numero documento(fattura/parc)
    /// </summary>
    public int ma_numdocf { get; set; }

    /// <summary>
    /// Riga documento (fattura/parc)
    /// </summary>
    public int ma_rigaf { get; set; }

    /// <summary>
    /// Importo riga
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ma_valore { get; set; }

    /// <summary>
    /// nome utente ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ma_opnome { get; set; } = null!;

    /// <summary>
    /// testo fattura, che è prelevato da tabvpar
    /// </summary>
    [Unicode(false)]
    public string? ma_testofat { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ma_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ma_datfin { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ma_flselnew { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string ma_flselold { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? ma_descope { get; set; }
}
