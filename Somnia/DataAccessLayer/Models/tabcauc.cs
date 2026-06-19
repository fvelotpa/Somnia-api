using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali di contabilita&apos;
/// </summary>
[Table("tabcauc")]
public partial class tabcauc
{
    /// <summary>
    /// Codice Causale
    /// </summary>
    [Key]
    public short tb_codcauc { get; set; }

    /// <summary>
    /// Descrizione Causale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_descauc { get; set; }

    /// <summary>
    /// Tipo registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipreg { get; set; } = null!;

    /// <summary>
    /// Tipo operazione S= saldo iniz R=riap conti Z=chius conti e altre .. (cctipmov)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipmov { get; set; } = null!;

    /// <summary>
    /// Conto Iva da Movimentare
    /// </summary>
    public int tb_contiva { get; set; }

    /// <summary>
    /// Obbligatorio la data docum.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbddoc { get; set; } = null!;

    /// <summary>
    /// Obbligatorio il num. doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbndoc { get; set; } = null!;

    /// <summary>
    /// Obbligatorio il num. protocollo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_obbnpro { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_5 { get; set; } = null!;

    public int tb_cd_1 { get; set; }

    public int tb_cd_2 { get; set; }

    public int tb_cd_3 { get; set; }

    public int tb_cd_4 { get; set; }

    public int tb_cd_5 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_1 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_2 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_3 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_4 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_5 { get; set; } = null!;

    public int tb_ca_1 { get; set; }

    public int tb_ca_2 { get; set; }

    public int tb_ca_3 { get; set; }

    public int tb_ca_4 { get; set; }

    public int tb_ca_5 { get; set; }

    /// <summary>
    /// Numero registro Iva
    /// </summary>
    public short tb_numregi { get; set; }

    /// <summary>
    /// Totalizz. Monte Acquisti
    /// </summary>
    public short tb_totmacq { get; set; }

    /// <summary>
    /// Segno Conto Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_segnoiva { get; set; } = null!;

    /// <summary>
    /// 2.o Conto Iva da movimentare
    /// </summary>
    public int tb_contiva2 { get; set; }

    /// <summary>
    /// Segno 2.o Conto Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_segnoiva2 { get; set; } = null!;

    /// <summary>
    /// Tipo 2.o registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipreg2 { get; set; } = null!;

    /// <summary>
    /// Numero 2.o registro Iva
    /// </summary>
    public short tb_numregi2 { get; set; }

    /// <summary>
    /// Entra nei cespiti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcesp { get; set; } = null!;

    /// <summary>
    /// Entra nelle ritenute
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flriten { get; set; } = null!;

    /// <summary>
    /// Entra nei dati Intra
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flintra { get; set; } = null!;

    /// <summary>
    /// Causale mov. cespiti (non usato)
    /// </summary>
    public short tb_caumovc { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tcd_10 { get; set; } = null!;

    public int tb_cd_6 { get; set; }

    public int tb_cd_7 { get; set; }

    public int tb_cd_8 { get; set; }

    public int tb_cd_9 { get; set; }

    public int tb_cd_10 { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_6 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_7 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_8 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_9 { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tca_10 { get; set; } = null!;

    public int tb_ca_6 { get; set; }

    public int tb_ca_7 { get; set; }

    public int tb_ca_8 { get; set; }

    public int tb_ca_9 { get; set; }

    public int tb_ca_10 { get; set; }

    /// <summary>
    /// Gestione data comp. iva (Blank=solo liq., R=liq+reg. ) non gestiti : P=solo plaf, Q=liq+plaf, T=liq+reg+plaf
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_gestdtciva { get; set; } = null!;

    /// <summary>
    /// cod Controp iva (prima)
    /// </summary>
    public short tb_ccontriva { get; set; }

    /// <summary>
    /// cod Controp iva (seconda)
    /// </summary>
    public short tb_ccontriva2 { get; set; }

    /// <summary>
    /// Causale secondaria (reg. collegata: es incasso/pagam)
    /// </summary>
    public short tb_caucsec { get; set; }

    /// <summary>
    /// Tipo contab. causale abilitata (0=tutte, 1=solo ordinarie az, 2=solo semplific. az. 3=prof. semplif. 4=az.ord e sempl (no prof)  5=prof ord. e sempl (no az) , 6=solo prof. ordinaria 7=ordin.az e prof 8=semplif. az e prof)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipcont { get; set; } = null!;

    /// <summary>
    /// Tipo mov. integrativo/normale S=solo integra. N=solo normale E=entrambi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_pnint { get; set; } = null!;

    /// <summary>
    /// Tipo uso causale (0=normale 1=rettifiche 2=doppio es. 3=sempre)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipuso { get; set; } = null!;

    /// <summary>
    /// Rilancia altre causali P=si S = no (ex: causale primaria/secondaria)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prisec { get; set; } = null!;

    /// <summary>
    /// Cod. caus. per semplificata (solo se caus.primaria)
    /// </summary>
    public short tb_codcause { get; set; }

    /// <summary>
    /// Cod. caus. per prof. semplificata (solo se caus.primaria)
    /// </summary>
    public short tb_codcaupse { get; set; }

    /// <summary>
    /// Cod. caus. per prof. ordinaria (solo se caus.primaria)
    /// </summary>
    public short tb_codcaupor { get; set; }

    /// <summary>
    /// Tipo doc. iva (0=nessuno/rel8 1=fattura/storno+ 2=nota accredito/storno- 3=nota addebito 4=corrisp. 5=reso corr. 6=mov.reg.Iva+ 7 Mov.reg.Iva-)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tdociva { get; set; } = null!;

    /// <summary>
    /// Stampa  su libro giornale S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stlg { get; set; } = null!;

    /// <summary>
    /// causale a sequenza obbligata (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_seqobb { get; set; } = null!;

    /// <summary>
    /// codice alfanumerico (genesys)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codcaucal { get; set; }

    /// <summary>
    /// Cod. piano dei conti (blank = indipendente dal pdc)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_codpcon { get; set; } = null!;

    /// <summary>
    /// data inizio validità (non usato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_cdatini { get; set; }

    /// <summary>
    /// data inizio validità (non usato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_cdatfin { get; set; }

    /// <summary>
    /// Causale mov. c.a. costi &apos; NEW
    /// </summary>
    public short tb_codcacad { get; set; }

    /// <summary>
    /// Causale mov. c.a.ricavi &apos; NEW
    /// </summary>
    public short tb_codcacaa { get; set; }

    /// <summary>
    /// Registrazione di acconto S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flacconto { get; set; } = null!;

    /// <summary>
    /// Serie proposta per docum. emessi
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_seriedocem { get; set; } = null!;

    /// <summary>
    /// (S/N) S = al cambio della serie documento, il numero registro IVA VENDITE deve venir letto dalla tabella numerazioni
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_regivaserie { get; set; } = null!;

    /// <summary>
    /// data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfin { get; set; }

    /// <summary>
    /// data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datini { get; set; }

    /// <summary>
    /// Flag per proporre le righe indicate nelle contropartite predefinite
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flpropcontr { get; set; } = null!;

    /// <summary>
    /// Tipo autofattura FE
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_fetipoaut { get; set; } = null!;

    [InverseProperty("cb_causaleNavigation")]
    public virtual ICollection<condban> condbans { get; set; } = new List<condban>();

    [InverseProperty("pn_causaleNavigation")]
    public virtual ICollection<prinot> prinots { get; set; } = new List<prinot>();
}
