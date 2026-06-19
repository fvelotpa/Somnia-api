using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Scheda di trasporto
/// </summary>
[PrimaryKey("sct_numdoc", "sct_anno", "sct_serie", "sct_tipork", "codditt")]
[Table("schetrasp")]
public partial class schetrasp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo documento/ordine
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sct_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short sct_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sct_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int sct_numdoc { get; set; }

    /// <summary>
    /// Soggetti vettore: 1=vettore1, 2=vettore2, A=altro(non gestito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sct_vetttipo { get; set; } = null!;

    /// <summary>
    /// Codice vettore (TABVETT)
    /// </summary>
    public short sct_vettcod { get; set; }

    /// <summary>
    /// Iscrizione albo autotrasportatori
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_vettalbo { get; set; }

    /// <summary>
    /// Soggetto committente: D=ditta corrente, C=cliente/fornitore, X=cliente/fornitore (dest. 1), Y=cliente/fornitore (dest.2), F=conto fatturazione, M=altro manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sct_commtipo { get; set; }

    /// <summary>
    /// Codice anagrafica committente, 0 se sct_commtipo=D,M (ANAGRA)
    /// </summary>
    public int sct_commcod { get; set; }

    /// <summary>
    /// Codice destinazione div. committente, 0 se sct_commtipo=D,C,F,M (DESTDIV)
    /// </summary>
    public int sct_commdest { get; set; }

    /// <summary>
    /// Committente: ragione sociale 1 (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_commrs1 { get; set; } = null!;

    /// <summary>
    /// Committente: ragione sociale 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_commrs2 { get; set; }

    /// <summary>
    /// Committente: indirizzo (valorizzato sempre)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string sct_commind { get; set; } = null!;

    /// <summary>
    /// Committente: CAP
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? sct_commcap { get; set; }

    /// <summary>
    /// Committente: Città (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_commcitt { get; set; } = null!;

    /// <summary>
    /// Committente: Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sct_commprov { get; set; }

    /// <summary>
    /// Committente: Codice stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sct_commstat { get; set; }

    /// <summary>
    /// Committente: Codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? sct_commcf { get; set; }

    /// <summary>
    /// Committente: Partita IVA (valorizzato sempre)
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string sct_commpi { get; set; } = null!;

    /// <summary>
    /// Committente: Telefono (valorizzato sempre)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string sct_commtel { get; set; } = null!;

    /// <summary>
    /// Committente: E-mail
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_commmail { get; set; }

    /// <summary>
    /// Soggetto caricatore: D=ditta corrente, C=cliente/fornitore, X=cliente/fornitore (dest. 1), Y=cliente/fornitore (dest.2), 1=vettore1, 2=vettore2, M=altro manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sct_caritipo { get; set; }

    /// <summary>
    /// Codice anagrafica caricatore, 0 se sct_caritipo=D,M (ANAGRA, anche per i vettori)
    /// </summary>
    public int sct_caricod { get; set; }

    /// <summary>
    /// Codice destinazione div. caricatore, 0 se sct_cartipo=D,C,F,M,1,2 (DESTDIV)
    /// </summary>
    public int sct_caridest { get; set; }

    /// <summary>
    /// Caricatore: ragione sociale 1 (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_carirs1 { get; set; } = null!;

    /// <summary>
    /// Caricatore: ragione sociale 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_carirs2 { get; set; }

    /// <summary>
    /// Caricatore: indirizzo (valorizzato sempre)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string sct_cariind { get; set; } = null!;

    /// <summary>
    /// Caricatore: CAP
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? sct_caricap { get; set; }

    /// <summary>
    /// Caricatore: Città (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_caricitt { get; set; } = null!;

    /// <summary>
    /// Caricatore: Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sct_cariprov { get; set; }

    /// <summary>
    /// Caricatore: Codice stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sct_caristat { get; set; }

    /// <summary>
    /// Caricatore: Codice fiscale
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? sct_caricf { get; set; }

    /// <summary>
    /// Caricatore: Partita IVA (valorizzato sempre)
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string sct_caripi { get; set; } = null!;

    /// <summary>
    /// Caricatore: Telefono (valorizzato sempre)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string sct_caritel { get; set; } = null!;

    /// <summary>
    /// Caricatore: E-mail
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_carimail { get; set; }

    /// <summary>
    /// Soggetto proprietario: D=ditta corrente, C=cliente/fornitore, X=cliente/fornitore (dest. 1), Y=cliente/fornitore (dest.2), F=conto fatturazione, M=altro manuale, N=non definito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sct_proptipo { get; set; }

    /// <summary>
    /// Codice anagrafica proprietario, 0 se sct_proptipo=D, M, N (ANAGRA)
    /// </summary>
    public int sct_propcod { get; set; }

    /// <summary>
    /// Codice destinazione div. proprietario, 0 se sct_proptipo=D,C,F,M,N (DESTDIV)
    /// </summary>
    public int sct_propdest { get; set; }

    /// <summary>
    /// Proprietario: ragione sociale 1 (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_proprs1 { get; set; } = null!;

    /// <summary>
    /// Proprietario: ragione sociale 2
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_proprs2 { get; set; }

    /// <summary>
    /// Proprietario: indirizzo (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string sct_propind { get; set; } = null!;

    /// <summary>
    /// Proprietario: CAP (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? sct_propcap { get; set; }

    /// <summary>
    /// Proprietario: Città (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_propcitt { get; set; } = null!;

    /// <summary>
    /// Proprietario: Provincia (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sct_propprov { get; set; }

    /// <summary>
    /// Proprietario: Codice stato (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sct_propstat { get; set; }

    /// <summary>
    /// Proprietario: Codice fiscale (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string? sct_propcf { get; set; }

    /// <summary>
    /// Proprietario: Partita IVA (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(11)]
    [Unicode(false)]
    public string sct_proppi { get; set; } = null!;

    /// <summary>
    /// Proprietario: Telefono (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string sct_proptel { get; set; } = null!;

    /// <summary>
    /// Proprietario: E-mail (valorizzato sempre, tranne quando sct_proptipo=N)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? sct_propmail { get; set; }

    /// <summary>
    /// Eventuali dichiarazioni (obbligatorio se sct_proptipo=N, ossia non definito)
    /// </summary>
    [Unicode(false)]
    public string? sct_evendich { get; set; }

    /// <summary>
    /// Tipologia merce
    /// </summary>
    [Unicode(false)]
    public string? sct_tipmerce { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sct_quant { get; set; }

    /// <summary>
    /// Peso
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal sct_peso { get; set; }

    /// <summary>
    /// Tipo luogo carico: D=ditta corrente,  W=ditta corrente (mag. 1 dest.), Z=ditta corrente (mag. 2 dest.), C=cliente/fornitore, X=cliente/fornitore (dest. 1), Y=cliente/fornitore (dest.2),  M=altro manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sct_lctipo { get; set; }

    /// <summary>
    /// Luogo carico: eventuale cod. conto relativo alla destinazione sotto
    /// </summary>
    public int sct_lcconto { get; set; }

    /// <summary>
    /// Luogo carico: eventuale cod. destinazione diversa del cod. magazzino scarico (DESTDIV)
    /// </summary>
    public int sct_lcdest { get; set; }

    /// <summary>
    /// Luogo carico: indirizzo (valorizzato sempre)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string sct_lcind { get; set; } = null!;

    /// <summary>
    /// Luogo carico: CAP
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? sct_lccap { get; set; }

    /// <summary>
    /// Luogo carico: Città (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_lccitt { get; set; } = null!;

    /// <summary>
    /// Luogo carico: Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sct_lcprov { get; set; }

    /// <summary>
    /// Luogo carico: Codice stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sct_lcstat { get; set; }

    /// <summary>
    /// Tipo luogo scarico: D=ditta corrente,  W=ditta corrente (mag. 1 dest.), Z=ditta corrente (mag. 2 dest.), C=cliente/fornitore, X=cliente/fornitore (dest. 1), Y=cliente/fornitore (dest.2),  M=altro manuale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? sct_lstipo { get; set; }

    /// <summary>
    /// Luogo scarico: eventuale cod. conto relativo alla destinazione sotto
    /// </summary>
    public int sct_lsconto { get; set; }

    /// <summary>
    /// Luogo scarico: eventuale cod. destinazione diversa 1 o 2 del documento (DESTDIV)
    /// </summary>
    public int sct_lsdest { get; set; }

    /// <summary>
    /// Luogo scarico: indirizzo (valorizzato sempre)
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string sct_lsind { get; set; } = null!;

    /// <summary>
    /// Luogo scarico: CAP
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? sct_lscap { get; set; }

    /// <summary>
    /// Luogo scarico: Città (valorizzato sempre)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_lscitt { get; set; } = null!;

    /// <summary>
    /// Luogo scarico: Provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? sct_lsprov { get; set; }

    /// <summary>
    /// Luogo scarico: Codice stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? sct_lsstat { get; set; }

    /// <summary>
    /// Eventuali istruzioni
    /// </summary>
    [Unicode(false)]
    public string? sct_istruz { get; set; }

    /// <summary>
    /// Città di compilazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_compcitt { get; set; } = null!;

    /// <summary>
    /// Nome/cognome compilatore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string sct_compilat { get; set; } = null!;
}
